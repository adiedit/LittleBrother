import socket
import os

current_dir = os.path.dirname(__file__)
newestFile = os.path.join(current_dir, "Can", "example.exe")

conn = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
conn.connect(('localhost', 8999))

isFinished = False
while not isFinished:
    while True:
        with open(newestFile, 'ab') as file:
            data = conn.recv(512)
            if not data:
                break
            file.write(data)
    print("Update complete.")
    isFinished = True
