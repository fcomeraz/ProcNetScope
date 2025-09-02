# ProcNetScope 🔍  
**Process-to-Network Diagnostic Utility for Windows**

ProcNetScope is a lightweight .NET 8 / C# 12 console tool that maps active TCP connections to their owning processes, enriches remote IPs with geo and organization data, and outputs a clear diagnostic snapshot of your system’s external communication.

---

## 📦 What It Does

- Enumerates currently **ESTABLISHED** TCP connections via `netstat -ano`
- Groups remote endpoints by **owning process (PID)**
- Displays **executable path**, **remote IP:Port**, and **reported organization (ASN/org)**
- Optionally enriches IPs using [ipinfo.io](https://ipinfo.io) (token optional)

---

## 🖥️ Console Output example
<img width="648" height="762" alt="image" src="https://github.com/user-attachments/assets/376015da-edc6-4965-8844-2bed31cedb0b" />


---

## ⚙️ Features

- ✅ Simple synchronous implementation
- 🌐 Skips bogon/private IPv4 addresses for geo lookup
- 🧯 Graceful failure: network/API errors are ignored
- 🔐 Token-less mode (subject to public rate limits) or authenticated mode

---

## 🛠️ Configuration Setup

1. Copy `app.template.config` to `app.config`
2. Fill in your API tokens or environment-specific values. If no token is provided, the application will still work—but with a limited number of requests due to public rate limits.
3. `app.config` is ignored by Git to protect sensitive data

