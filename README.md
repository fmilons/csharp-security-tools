# C# security tools

Two small Windows Forms programs written for Dr. Liu's C# programming assignments at Savannah State University (B.S. Computer Science). Each folder is a separate Visual Studio solution targeting .NET Framework 2.0.

## virus-signature-scanner

Homework 11. A signature-based file scanner. You pick a folder of files to scan and a folder of sample "virus" files; the text of each sample file is treated as a signature. The scan reads every target file and prints `Infected` under any file whose contents contain one of the signatures.

Main code: `virus-signature-scanner/Liu_HW11/Form1.cs`.

## port-scanner

Homework 23. Enter an IP address and the program tries a TCP connection to each port in a fixed list (8080, 51372, 31146, 4145) and reports it as open or closed. A second button starts a TCP listener on a port you enter, on a thread-pool thread, so you can open a port locally and scan it. Output from the background thread is marshaled back to the UI with `Control.Invoke`.

Main code: `port-scanner/Port_scan/Form1.cs` and `MyReceive.cs`.

Known limitation: the scan reuses one `TcpClient` for every port, so after the first successful connection the remaining ports are reported as closed. Creating a new client per port would fix it.

## Building

Open any `.sln` in Visual Studio on Windows; Visual Studio will offer to retarget the old .NET 2.0 projects.

Use the port scanner only on machines and networks you own or have permission to test.
