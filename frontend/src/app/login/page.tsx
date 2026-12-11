"use client";
import { useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Header,Footer } from "@/components/header";
import { api,saveToken } from "@/lib/api";
export default function LoginPage(){
 const [email,setEmail]=useState("");const [password,setPassword]=useState("");const [message,setMessage]=useState("");const [loading,setLoading]=useState(false);const router=useRouter();
 async function submit(e:React.FormEvent){e.preventDefault();setMessage("");setLoading(true);try{const data=await api<{token:string}>("/auth/login",{method:"POST",body:JSON.stringify({email,password})});saveToken(data.token);const raw=data.token.split(".")[1].replace(/-/g,"+").replace(/_/g,"/");const payload=JSON.parse(atob(raw+"=".repeat((4-raw.length%4)%4)));const role=payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]||payload.role;router.replace(role==="Admin"?"/admin":"/account");}catch(err){setMessage(err instanceof Error?err.message:"Sign in failed.");}finally{setLoading(false);}}
 return <><Header/><main className="page-shell"><form className="form-card" onSubmit={submit}><div className="eyebrow">GOOD TO HAVE YOU BACK</div><h1>Sign in<span style={{color:"#9aa34c"}}>.</span></h1><p>Pick up where your personal rotation left off.</p><div className="field"><label htmlFor="email">EMAIL ADDRESS</label><input id="email" type="email" required value={email} onChange={e=>setEmail(e.target.value)} placeholder="you@example.com"/></div><div className="field"><label htmlFor="password">PASSWORD</label><input id="password" type="password" required minLength={8} value={password} onChange={e=>setPassword(e.target.value)} placeholder="At least 8 characters"/></div>{message&&<p className="error-text">{message}</p>}<button disabled={loading} className="button-dark full-button" type="submit">{loading?"SIGNING IN…":"SIGN IN ↗"}</button><p className="form-note">New around here? <Link href="/register" style={{color:"var(--ink)",fontWeight:700}}>Create an account</Link></p></form></main><Footer/></>;
}
