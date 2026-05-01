import { useState } from "react";
import { api } from "./api";
import Chat from "./Chat";

export default function App() {
  const [loggedIn, setLoggedIn] = useState(false);
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  const login = async () => {
    await api.post("/api/auth/login", {
      username,
      passwordHash: password
    });

    setLoggedIn(true);
  };

  const register = async () => {
    await api.post("/api/auth/register", {
      username,
      passwordHash: password
    });
  };

  if (loggedIn) return <Chat />;

  return (
    <div style={{ padding: 50 }}>
      <h2>Login / Register</h2>

      <input placeholder="Username" onChange={e => setUsername(e.target.value)} />
      <br /><br />

      <input type="password" onChange={e => setPassword(e.target.value)} />
      <br /><br />

      <button onClick={login}>Login</button>
      <button onClick={register}>Register</button>
    </div>
  );
}