// Ep06 — the shape of one game as the API sends it (GameDto, camelCase JSON).
// An interface is a promise about shape: TypeScript checks our code against it.
export interface Game {
  id: number;
  title: string;
  genre: string;
  price: number;
  releaseDate: string; // ISO date text, e.g. "2026-03-14"
  imageUrl: string | null;
}
