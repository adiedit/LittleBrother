import socket, time
import http.server
import socketserver
import os
from secrets import choice
from pathlib import Path

def choice_chars(length, chars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"):
  """Generate random characters of given length."""
  return ''.join(choice(chars) for _ in range(length))

client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client_socket.bind(('localhost', 5999))
client_socket.listen(1)
while True:
    conn, addr = client_socket.accept()
    print("Connection from:", addr)
    while True:
        time.sleep(5)
        data = conn.recv(512)
        if not data:
            break
        print("Received:", data.decode())
        if data.decode() == '123456':
            print("Sending: Correct!")
            conn.send(b'Correct!')
            folderName = str(choice_chars(15))
            current_dir = os.path.dirname(__file__)
            print("Creating folder:",current_dir, folderName)
            os.mkdir(os.path.join(current_dir, folderName))
            file_path = Path(os.path.join(current_dir, folderName, 'test.txt'))
            file_path.touch(exist_ok=True)

            print("Sending:"+ '/'+str(folderName) +'/test.txt')
            conn.send(bytes("http://localhost:8000"+'/'+str(folderName)+'/test.txt', 'utf-8'))
            http.server.__file__ = str(file_path)
            with socketserver.TCPServer(("", 8000), http.server.SimpleHTTPRequestHandler) as httpd:
                httpd.serve_forever()
                time.sleep(10)
                httpd.server_close()
            break

        else:
            print("Sending: Incorrect!")
            conn.send(b'Incorrect!')
            break
    conn.close()