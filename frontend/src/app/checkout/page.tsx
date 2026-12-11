"use client";
import { useState } from "react";
import Link from "next/link";
import { CheckCircle2 } from "lucide-react";
import { Header,Footer } from "@/components/header";
import { useStore } from "@/components/store-provider";
import { api,getToken } from "@/lib/api";
export default function CheckoutPage(){
 const {cart,total,clear}=useStore();const [done,setDone]=useState(false);const [orderId,setOrderId]=useState("");const [loading,setLoading]=useState(false);const [error,setError]=useState("");
 async function placeOrder(){
  if(!cart.length)return;
  if(!getToken()){setError("Please sign in or create an account before placing an order.");return;}
  setLoading(true);setError("");
  try{const data=await api<{id:string}>("/orders",{method:"POST",body:JSON.stringify({items:cart.map(x=>({productId:x.product.id,quantity:x.quantity,size:x.size}))})});setOrderId(data.id);clear();setDone(true);}
  catch(e){setError(e instanceof Error?e.message:"Could not place the order.");}
  finally{setLoading(false);}
 }
 return <><Header/><main className="page-shell"><div className="eyebrow">LAST STEP, NO STRESS</div>{done?<div className="empty-state"><CheckCircle2 size={42} strokeWidth={1.3}/><h2>Order placed. You’re all set.</h2><p>Your order {orderId.slice(0,8)} is pending. No payment has been taken.</p><Link href="/account" className="button-dark">VIEW YOUR ORDER ↗</Link></div>:<><div className="page-heading"><div><h1>Checkout<span style={{color:"#9aa34c"}}>.</span></h1><p>A test checkout — no real payment or card details.</p></div></div>{!cart.length?<div className="empty-state"><h2>Your bag is empty.</h2><Link href="/products" className="button-dark">BACK TO SHOP</Link></div>:<div className="cart-layout"><section><div className="notice">DEMO MODE — Place a test order. This does not charge you.</div><h2 style={{fontFamily:"Space Grotesk"}}>Order details</h2>{cart.map(x=><div className="summary-line" key={x.product.id+x.size}><span>{x.quantity} × {x.product.name} ({x.size})</span><strong>${(x.product.price*x.quantity).toFixed(2)}</strong></div>)}<div className="summary-line summary-total"><span>Total</span><span>${total.toFixed(2)}</span></div>{error&&<p className="error-text">{error} {error.toLowerCase().includes("sign in")&&<Link href="/login">Sign in</Link>}</p>}<button disabled={loading} className="button-dark full-button" onClick={placeOrder}>{loading?"PLACING ORDER…":"PLACE TEST ORDER ↗"}</button></section><aside className="summary"><h2>Payment</h2><p className="form-note">No payment gateway is connected. The order will be created with Pending status and can be updated from the admin panel.</p><div className="summary-line"><span>Due now</span><strong>$0.00</strong></div><div className="summary-line"><span>Demo order total</span><strong>${total.toFixed(2)}</strong></div></aside></div>}</>}</main><Footer/></>;
}
