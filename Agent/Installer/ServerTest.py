import socket, time, http.server, socketserver, shutil, os
from secrets import choice
from pathlib import Path 

filename = 'rufus-4.2.exe'
folderToCopy = 'CopyMeFolder'
current_dir = os.path.dirname(__file__)

class Handler(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=current_dir, **kwargs)
    

def choice_chars(length, chars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"):
  """Generate random characters of given length."""
  return ''.join(choice(chars) for _ in range(length))

client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client_socket.bind(('localhost', 5999))
client_socket.listen(1)

finished = False
while not finished:
    conn, addr = client_socket.accept()
    print("Connection from:", addr)
    while True:
        data = conn.recv(512)
        if not data:
            break
        print("Received:", data.decode())
        if data.decode() == '123456':
            print("Sending: Correct!")
            conn.send(b'Correct!')
            folderName = str(choice_chars(15))


            print("Creating folder:",current_dir, folderName)
            
            os.mkdir(os.path.join(current_dir, folderName))
            file_path = Path(os.path.join(current_dir, folderName, 'FolderCreator.txt')) # creating empty file for creating folder
            file_path.touch(exist_ok=True)
            print("Coping file:", os.path.join(current_dir, folderToCopy, filename))
            shutil.copy(os.path.join(current_dir, folderToCopy, filename), os.path.join(current_dir, folderName, filename))

            print("Sending:"+ '/'+str(folderName) +'/'+filename)
            conn.send(bytes(filename, 'utf-8'))
            conn.send(bytes("http://localhost:8000"+'/'+str(folderName)+'/'+filename, 'utf-8'))

            with socketserver.TCPServer(("", 8000), Handler) as httpd:
                httpd.handle_request()
                httpd.server_close()
            conn.close()
            shutil.rmtree(os.path.join(current_dir, folderName), ignore_errors=True)
            finished = True
            break

        else:
            print("Sending: Incorrect!")
            conn.send(b'Incorrect!')
    