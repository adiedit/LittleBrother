import socket
import os
from time import sleep
from time import *          
import time
from OpenSSL import crypto

client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
client_socket.bind(('localhost', 8999))
client_socket.listen(1)


newestVersion = "V1.1"
fileName = 'cmd.exe'

current_dir = os.path.dirname(__file__)
newestFile = os.path.join(current_dir, "Versions", newestVersion, fileName)

k = crypto.PKey()
k.generate_key(crypto.TYPE_RSA, 4096)

def CheckIfMessageIsValid(msg):
    return msg.startswith("|Little->") and msg.endswith("<-Brother|")

def ConvertToReadableMessage(msg):
    return msg[9:len(msg)-10]

def ConvertToClientReadableMessage(msg):
    return "|Little->" + msg + "<-Brother|"

isFinished = False
while not isFinished:
    conn, addr = client_socket.accept()
    print("Connection from:", addr)

    while True:
        data = conn.recv(512)
        if not data:
           break
        msg = data.decode()
        print("Received:", msg)

        if not CheckIfMessageIsValid(msg):
            print("Invalid message format.")
            conn.send(b"Invalid message format.")
            break
        if ConvertToReadableMessage(msg) == "Public:":
            data = conn.recv(512)
            msg = data.decode()
            if not CheckIfMessageIsValid(msg):
                print("Invalid message format.")
                conn.send(b"Invalid message format.")
                break
            clientPublicKey = ConvertToReadableMessage(msg)
            print("Client Public Key:", clientPublicKey)
            ServerPublicKey = crypto.dump_publickey(crypto.FILETYPE_PEM, k)[26:]
            ServerPublicKey = ServerPublicKey[:len(ServerPublicKey)-26]
            print("Sending:", ServerPublicKey)
            ServerPublicKey = ServerPublicKey.replace(b'\n', b'')
            conn.send(bytes(ConvertToClientReadableMessage(ServerPublicKey.decode()), 'utf-8'))
            isFinished = True
            break
            #continue


        # msg = ConvertToReadableMessage(msg)
        # version = msg.split("My Version is ")[1]
        # print(version)
        # if version == newestVersion:
        #     conn.send(bytes(ConvertToClientReadableMessage("none"), 'utf-8'))
        #     isFinished = True
        #     break
        # else:
        #     conn.send(bytes(ConvertToClientReadableMessage("update"), 'utf-8'))
        #     conn.send(bytes(str(os.path.getsize(newestFile)) + "<|>" + fileName, 'utf-8'))
        #     sleep(1)
        # with conn, open(newestFile, "rb") as f:
        #     print("Sending file:", newestFile)
        #     while chunk := f.read(8192):
        #         print(chunk.hex())
        #         conn.sendall(chunk)
        #     try:
        #         print("File sent successfully.")
        #         conn.shutdown(socket.SHUT_WR)
        #     except OSError:
        #         pass
        #with open(newestFile, "rb") as f:
        #    while True:
        #        data = f.read(512)
        #        if not data:
        #            break
        #        print(data.hex())
        #        conn.send(data)
            isFinished = True
            break
# import socket, os

# HOST, PORT = "127.0.0.1", 8999
# fileName = "cmd.exe"
# current_dir = os.path.dirname(__file__)
# file_path = os.path.join(current_dir, "Versions", "V1.1", fileName)

# server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
# server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
# server.bind((HOST, PORT))
# server.listen(1)
# print(f"Listening on {HOST}:{PORT}")

# conn, addr = server.accept()
# print("Connection from:", addr)
# with conn, open(file_path, "rb") as f:
#     while chunk := f.read(8192):
#         conn.sendall(chunk)
#     # Signal EOF so the C# CopyToAsync finishes
#     try:
#         conn.shutdown(socket.SHUT_WR)
#     except OSError:
#         pass

# server.close()
# print("Done.")