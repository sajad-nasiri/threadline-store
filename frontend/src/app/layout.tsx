import type { Metadata } from "next";
import "./globals.css";
import { StoreProvider } from "@/components/store-provider";
export const metadata: Metadata = {
  title: "THREADLINE — Streetwear for your own lane",
  description: "Everyday streetwear, designed to move with you."
};
export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return <html lang="en"><body><StoreProvider>{children}</StoreProvider></body></html>;
}
