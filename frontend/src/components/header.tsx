"use client";
import Link from "next/link";
import { ArrowUpRight, Menu, Search, ShoppingBag, UserRound } from "lucide-react";
import { useStore } from "./store-provider";
export function Header() {
  const {count} = useStore();
  return <header className="header">
    <Link href="/" className="wordmark">THREADLINE<span>®</span></Link>
    <nav className="nav"><Link href="/products">Shop all</Link><Link href="/categories">Collections</Link><a href="/#story">Our story</a></nav>
    <div className="header-actions"><Link href="/products" aria-label="Search"><Search size={18}/></Link><Link href="/account" aria-label="Account"><UserRound size={18}/></Link><Link href="/cart" className="bag-link"><ShoppingBag size={18}/><span>Bag ({count})</span></Link><button className="icon-button mobile-menu" aria-label="Menu"><Menu size={20}/></button></div>
  </header>;
}
export function Footer(){return <footer className="footer"><span>THREADLINE® © 2026</span><span>Good clothes. No noise.</span><Link href="/products">Explore the drop <ArrowUpRight size={14}/></Link></footer>}
