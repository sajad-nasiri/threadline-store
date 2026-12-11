"use client";
import { useMemo,useState } from "react";
import { Header,Footer } from "@/components/header";
import { ProductCard } from "@/components/product-card";
import { useStore } from "@/components/store-provider";
export default function ProductsPage(){
 const {products,productsLoading}=useStore();const [category,setCategory]=useState("All pieces");
 const cats=["All pieces",...Array.from(new Set(products.map(p=>p.category)))];
 const filtered=useMemo(()=>category==="All pieces"?products:products.filter(p=>p.category===category),[category,products]);
 return <><Header/><main className="page-shell"><div className="page-heading"><div><div className="eyebrow">THE THREADLINE EDIT</div><h1>All pieces<span style={{color:"#9aa34c"}}>.</span></h1><p>Everyday staples. Better fits. Your own lane.</p></div><span className="muted" style={{fontSize:11}}>{filtered.length} PIECES</span></div><div className="filters">{cats.map(c=><button key={c} className={`filter-chip ${category===c?"active":""}`} onClick={()=>setCategory(c)}>{c}</button>)}</div>{productsLoading?<p>Loading the collection…</p>:filtered.length?<div className="product-grid">{filtered.map(p=><ProductCard key={p.id} product={p}/>)}</div>:<p className="notice">No products available yet.</p>}</main><Footer/></>;
}
