const PLACEHOLDER_SVG = (width: number, height: number) =>
  `data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='${width}' height='${height}' viewBox='0 0 ${width} ${height}'%3E%3Crect fill='%23f0f0f0' width='${width}' height='${height}'/%3E%3Ctext fill='%23999' font-family='sans-serif' font-size='${Math.min(width, height) * 0.08}' x='50%25' y='50%25' text-anchor='middle' dy='.3em'%3ENo Image%3C/text%3E%3C/svg%3E`;

export const PLACEHOLDER = {
  SM: PLACEHOLDER_SVG(48, 48),
  MD: PLACEHOLDER_SVG(80, 60),
  LG: PLACEHOLDER_SVG(400, 250),
  XL: PLACEHOLDER_SVG(600, 400),
};