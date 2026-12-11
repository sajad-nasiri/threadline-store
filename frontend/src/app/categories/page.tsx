"use client";
import Link from "next/link";
import { ArrowUpRight } from "lucide-react";
import { Header,Footer } from "@/components/header";
import { useStore } from "@/components/store-provider";
export default function CategoriesPage(){
 const {products}=useStore();const categories=Array.from(new Map(products.map(p=>[p.category,p])).entries());
 return <><Header/><main className="page-shell"><div className="page-heading"><div><div className="eyebrow">FIND YOUR ROTATION</div><h1>Collections<span style={{color:"#9aa34c"}}>.</span></h1><p>Pick a lane. Make it yours.</p></div></div><div className="category-list">{categories.map(([name,p],i)=><Link key={name} className="category-card" href={`/categories/${encodeURIComponent(name)}`}><img src={p.image} alt={name}/><div className="category-text"><small>{String(i+1).padStart(2,"0")} / COLLECTION</small><h2>{name}</h2><small>Explore the collection <ArrowUpRight size={12} style={{verticalAlign:"middle"}}/></small></div></Link>)}</div>{!categories.length&&<p>No collections available yet.</p>}</main><Footer/></>;
}
