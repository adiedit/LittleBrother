import socket, time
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
        else:
            print("Sending: Incorrect!")
            conn.send(b'Incorrect!')
    conn.close()