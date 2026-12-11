"use client";
import { createContext, useContext, useEffect, useMemo, useState } from "react";
import type { Product } from "@/lib/products";
import { api } from "@/lib/api";
export type CartLine = { product: Product; size: string; quantity: number };
type ApiProduct={id:string;name:string;category:string;price:number;oldPrice?:number|null;color:string;imageUrl:string;description:string;sizes:string[];isActive?:boolean};
type StoreContextType = { cart: CartLine[]; products: Product[]; productsLoading:boolean; refreshProducts:()=>Promise<void>; add: (product: Product, size: string) => void; remove: (id: string, size: string) => void; update: (id: string, size: string, quantity: number) => void; clear: () => void; count: number; total: number };
const StoreContext = createContext<StoreContextType | null>(null);
export function StoreProvider({ children }: { children: React.ReactNode }) {
  const [cart,setCart]=useState<CartLine[]>([]);
  const [products,setProducts]=useState<Product[]>([]);
  const [productsLoading,setProductsLoading]=useState(true);
  async function refreshProducts(){
    try{
      const data=await api<ApiProduct[]>("/products");
      setProducts(data.map(p=>({id:p.id,name:p.name,category:p.category,price:Number(p.price),oldPrice:p.oldPrice==null?undefined:Number(p.oldPrice),color:p.color,image:p.imageUrl,description:p.description,sizes:p.sizes})));
    }catch(error){console.error("Could not load catalog from API",error);setProducts([]);}
    finally{setProductsLoading(false);}
  }
  useEffect(()=>{try{const saved=localStorage.getItem("threadline-cart");if(saved)setCart(JSON.parse(saved));}catch{} void refreshProducts();},[]);
  useEffect(()=>{localStorage.setItem("threadline-cart",JSON.stringify(cart));},[cart]);
  const value=useMemo(()=>({
    cart,products,productsLoading,refreshProducts,
    add:(product:Product,size:string)=>setCart(old=>{const found=old.find(x=>x.product.id===product.id&&x.size===size);return found?old.map(x=>x===found?{...x,quantity:x.quantity+1}:x):[...old,{product,size,quantity:1}];}),
    remove:(id:string,size:string)=>setCart(old=>old.filter(x=>!(x.product.id===id&&x.size===size))),
    update:(id:string,size:string,quantity:number)=>setCart(old=>quantity<1?old.filter(x=>!(x.product.id===id&&x.size===size)):old.map(x=>x.product.id===id&&x.size===size?{...x,quantity}:x)),
    clear:()=>setCart([]),count:cart.reduce((sum,x)=>sum+x.quantity,0),total:cart.reduce((sum,x)=>sum+x.product.price*x.quantity,0)
  }),[cart,products,productsLoading]);
  return <StoreContext.Provider value={value}>{children}</StoreContext.Provider>;
}
export function useStore(){const context=useContext(StoreContext);if(!context)throw new Error("useStore must be used within StoreProvider");return context;}
