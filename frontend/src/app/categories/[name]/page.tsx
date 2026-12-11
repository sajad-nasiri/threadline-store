"use client";
import Link from "next/link";
import { useParams } from "next/navigation";
import { Header,Footer } from "@/components/header";
import { ProductCard } from "@/components/product-card";
import { useStore } from "@/components/store-provider";
export default function CategoryPage(){
 const params=useParams<{name:string}>();const category=decodeURIComponent(params.name);const {products}=useStore();
 const items=products.filter(p=>p.category.toLowerCase()===category.toLowerCase());
 return <><Header/><main className="page-shell"><div className="eyebrow"><Link href="/categories">COLLECTIONS</Link> / {category.toUpperCase()}</div><div className="page-heading"><div><h1>{category}<span style={{color:"#9aa34c"}}>.</span></h1><p>Considered pieces, built for your everyday.</p></div><span className="muted" style={{fontSize:11}}>{items.length} PIECES</span></div>{items.length?<div className="product-grid">{items.map(p=><ProductCard key={p.id} product={p}/>)}</div>:<p>No products in this collection yet.</p>}</main><Footer/></>;
}
