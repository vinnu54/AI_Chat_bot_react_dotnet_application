import { useState } from "react";
import { api } from "./api";

export default function Chat() {
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState("");

  const sendMessage = async () => {
    if (!input) return;

    const res = await api.post("/api/chat", { message: input });

    setMessages([
      ...messages,
      { role: "user", text: input },
      { role: "ai", text: res.data.reply }
    ]);

    setInput("");
  };

  return (
    <div style={{ padding: 20 }}>
      <h2>AI Chat</h2>

      <div style={{ minHeight: 300 }}>
        {messages.map((m, i) => (
          <div key={i}>
            <b>{m.role}:</b> {m.text}
          </div>
        ))}
      </div>

      <input
        value={input}
        onChange={(e) => setInput(e.target.value)}
        placeholder="Ask something..."
      />

      <button onClick={sendMessage}>Send</button>
    </div>
  );
}