"use client";
import { useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Header,Footer } from "@/components/header";
import { api,saveToken } from "@/lib/api";
export default function RegisterPage(){
 const [name,setName]=useState("");const [email,setEmail]=useState("");const [password,setPassword]=useState("");const [message,setMessage]=useState("");const [loading,setLoading]=useState(false);const router=useRouter();
 async function submit(e:React.FormEvent){e.preventDefault();setMessage("");setLoading(true);try{const data=await api<{token:string}>("/auth/register",{method:"POST",body:JSON.stringify({name,email,password})});if(!data.token)throw new Error("Account created but sign-in token was not returned. Please sign in.");saveToken(data.token);router.replace("/account");}catch(err){setMessage(err instanceof Error?err.message:"Registration failed.");}finally{setLoading(false);}}
 return <><Header/><main className="page-shell"><form className="form-card" onSubmit={submit}><div className="eyebrow">JOIN THE ROTATION</div><h1>Make it yours<span style={{color:"#9aa34c"}}>.</span></h1><p>Create an account to keep your orders in one place.</p><div className="field"><label htmlFor="name">YOUR NAME</label><input id="name" required value={name} onChange={e=>setName(e.target.value)} placeholder="Name"/></div><div className="field"><label htmlFor="email">EMAIL ADDRESS</label><input id="email" type="email" required value={email} onChange={e=>setEmail(e.target.value)} placeholder="you@example.com"/></div><div className="field"><label htmlFor="password">PASSWORD</label><input id="password" type="password" required minLength={8} value={password} onChange={e=>setPassword(e.target.value)} placeholder="At least 8 characters"/></div>{message&&<p className="error-text">{message}</p>}<button disabled={loading} className="button-dark full-button" type="submit">{loading?"CREATING ACCOUNT…":"CREATE ACCOUNT ↗"}</button><p className="form-note">Already have an account? <Link href="/login" style={{color:"var(--ink)",fontWeight:700}}>Sign in</Link></p></form></main><Footer/></>;
}
