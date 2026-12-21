// Ep10 — cart tests. The cart is pure logic (signals in, computed
// values out), which makes it the easiest thing in the app to test.
// Arrange, Act, Assert — same rhythm as the API tests.
import { TestBed } from '@angular/core/testing';
import { CartService } from './cart.service';
import type { Game } from '../models/game';

const starfall: Game = {
  id: 1, title: 'Starfall Odyssey', genre: 'RPG', price: 59.99,
  releaseDate: '2025-03-14', imageUrl: null,
};
const neon: Game = {
  id: 2, title: 'Neon Drift', genre: 'Racing', price: 39.99,
  releaseDate: '2025-06-20', imageUrl: null,
};

describe('CartService', () => {
  let cart: CartService;

  beforeEach(() => {
    localStorage.clear(); // every test starts with an empty basket
    TestBed.configureTestingModule({});
    cart = TestBed.inject(CartService);
    cart.clear();
  });

  it('starts empty: count 0, total 0', () => {
    expect(cart.count()).toBe(0);
    expect(cart.total()).toBe(0);
  });

  it('adding the same game twice makes one line with qty 2', () => {
    cart.add(starfall);
    cart.add(starfall);
    expect(cart.items().length).toBe(1);
    expect(cart.count()).toBe(2);
    expect(cart.total()).toBeCloseTo(119.98);
  });

  it('total adds up across different games', () => {
    cart.add(starfall);
    cart.add(neon);
    expect(cart.count()).toBe(2);
    expect(cart.total()).toBeCloseTo(99.98);
  });

  it('setQty to zero removes the line', () => {
    cart.add(starfall);
    cart.setQty(1, 0);
    expect(cart.items().length).toBe(0);
  });

  it('remove deletes only that game', () => {
    cart.add(starfall);
    cart.add(neon);
    cart.remove(1);
    expect(cart.items().map((i) => i.gameId)).toEqual([2]);
  });
});
