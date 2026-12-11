const API_BASE = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5080/api";
export function getToken(): string | null {
  if (typeof window === "undefined") return null;
  return localStorage.getItem("threadline-token");
}
export function saveToken(token: string) {
  localStorage.setItem("threadline-token", token);
}
export function clearToken() {
  localStorage.removeItem("threadline-token");
}
export async function api<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers: Record<string,string> = { "Content-Type":"application/json", ...(init.headers as Record<string,string> || {}) };
  const token=getToken();
  if(token) headers.Authorization=`Bearer ${token}`;
  const response=await fetch(`${API_BASE}${path}`,{...init,headers,cache:"no-store"});
  if(!response.ok) {
    const body=await response.json().catch(()=>null);
    throw new Error(body?.message || `Request failed (${response.status})`);
  }
  if(response.status===204) return undefined as T;
  return response.json() as Promise<T>;
}
