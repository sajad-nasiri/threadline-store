import Link from "next/link";
import type { Product } from "@/lib/products";
export function ProductCard({product}:{product:Product}) {
 return <Link className="product-card" href={`/products/${product.id}`}>
   <div className="product-image-wrap">{product.badge && <span className="product-badge">{product.badge}</span>}<img src={product.image} alt={product.name}/><span className="quick-view">View piece ↗</span></div>
   <div className="product-meta"><div><h3>{product.name}</h3><p>{product.color} · {product.category}</p></div><strong>${product.price}</strong></div>
 </Link>
}
