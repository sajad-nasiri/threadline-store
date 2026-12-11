"use client";
import { useState } from "react";
import { useParams } from "next/navigation";
import Link from "next/link";
import { ArrowLeft,ArrowUpRight,Check } from "lucide-react";
import { Header,Footer } from "@/components/header";
import { useStore } from "@/components/store-provider";
export default function ProductDetail(){
 const params=useParams<{id:string}>();const {products,productsLoading,add}=useStore();const product=products.find(p=>p.id===params.id);
 const [size,setSize]=useState("");const [added,setAdded]=useState(false);
 if(!product)return <><Header/><main className="page-shell"><h1>{productsLoading?"Loading product…":"Piece not found"}</h1><p>{productsLoading?"Fetching product details.":"The product may have been removed from the catalog."}</p><Link className="button-dark" href="/products">Back to shop</Link></main></>;
 return <><Header/><main className="page-shell"><Link href="/products" className="eyebrow"><ArrowLeft size={13}/> BACK TO SHOP</Link><div className="detail-layout"><img className="detail-image" src={product.image} alt={product.name}/><section className="detail-info"><div className="eyebrow">{product.category.toUpperCase()} / THREADLINE STUDIO</div><h1>{product.name}</h1><div className="price-line">${product.price}.00 {product.oldPrice&&<span className="muted" style={{textDecoration:"line-through",fontSize:13,marginLeft:8}}>${product.oldPrice}.00</span>}</div><p className="detail-description">{product.description}</p><p style={{fontSize:11,fontWeight:700}}>COLOR — <span className="muted" style={{fontWeight:400}}>{product.color}</span></p><div style={{display:"flex",justifyContent:"space-between",marginTop:27}}><span style={{fontSize:11,fontWeight:700}}>SELECT SIZE</span><span className="muted" style={{fontSize:10}}>True to size</span></div><div className="size-row">{product.sizes.map(s=><button key={s} onClick={()=>setSize(s)} className={`size-button ${size===s?"selected":""}`}>{s}</button>)}</div><button className="button-dark full-button" onClick={()=>{if(!size){alert("Please select a size first.");return;}add(product,size);setAdded(true);setTimeout(()=>setAdded(false),1800)}}>{added?<><Check size={15}/> ADDED TO BAG</>:<>ADD TO BAG — ${product.price} <ArrowUpRight size={15}/></>}</button><div className="notice">✳ Easy everyday wear. Mock checkout available — no real payment is collected.</div></section></div></main><Footer/></>;
}
