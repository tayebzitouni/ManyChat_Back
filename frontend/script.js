const input = document.querySelector("#apiBase");
const status = document.querySelector("#status");
document.querySelector("#check").addEventListener("click", async () => {
  status.textContent = "Checking...";
  try {
    const base = input.value.replace(/\/$/, "");
    const response = await fetch(`${base}/swagger/index.html`, { mode: "no-cors" });
    status.textContent = response ? "API reachable or protected by CORS" : "No response";
  } catch {
    status.textContent = "No local API response";
  }
});
