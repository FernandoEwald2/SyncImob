/**
 * MD5 (RFC 1321) em hexadecimal. A API recebe a senha já em MD5, e o navegador não oferece MD5
 * nativo (Web Crypto só tem SHA). Implementação própria para não depender de pacote de terceiros.
 */
export function md5(texto: string): string {
  const bytes = new TextEncoder().encode(texto);
  const tamanhoBits = bytes.length * 8;
  const total = (((bytes.length + 8) >>> 6) + 1) * 16;
  const palavras = new Uint32Array(total);
  for (let i = 0; i < bytes.length; i++) {
    palavras[i >>> 2] |= bytes[i] << ((i % 4) * 8);
  }
  palavras[bytes.length >>> 2] |= 0x80 << ((bytes.length % 4) * 8);
  palavras[total - 2] = tamanhoBits >>> 0;
  palavras[total - 1] = Math.floor(tamanhoBits / 0x100000000);

  const s = [7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22, 5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20,
    5, 9, 14, 20, 4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23, 6, 10, 15, 21, 6, 10, 15, 21, 6, 10,
    15, 21, 6, 10, 15, 21];
  const k = Array.from({ length: 64 }, (_, i) => Math.floor(Math.abs(Math.sin(i + 1)) * 0x100000000) >>> 0);

  let a0 = 0x67452301, b0 = 0xefcdab89, c0 = 0x98badcfe, d0 = 0x10325476;
  for (let bloco = 0; bloco < total; bloco += 16) {
    let a = a0, b = b0, c = c0, d = d0;
    for (let i = 0; i < 64; i++) {
      let f: number, g: number;
      if (i < 16) { f = (b & c) | (~b & d); g = i; }
      else if (i < 32) { f = (d & b) | (~d & c); g = (5 * i + 1) % 16; }
      else if (i < 48) { f = b ^ c ^ d; g = (3 * i + 5) % 16; }
      else { f = c ^ (b | ~d); g = (7 * i) % 16; }
      const temp = d;
      d = c;
      c = b;
      const soma = (a + f + k[i] + palavras[bloco + g]) >>> 0;
      b = (b + ((soma << s[i]) | (soma >>> (32 - s[i])))) >>> 0;
      a = temp;
    }
    a0 = (a0 + a) >>> 0; b0 = (b0 + b) >>> 0; c0 = (c0 + c) >>> 0; d0 = (d0 + d) >>> 0;
  }

  return [a0, b0, c0, d0]
    .map((v) => [0, 8, 16, 24].map((desloc) => ((v >>> desloc) & 0xff).toString(16).padStart(2, '0')).join(''))
    .join('');
}
