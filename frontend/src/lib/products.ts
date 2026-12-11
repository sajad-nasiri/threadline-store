export type Product = {
  id: string;
  name: string;
  category: string;
  price: number;
  oldPrice?: number;
  color: string;
  badge?: string;
  image: string;
  description: string;
  sizes: string[];
};
