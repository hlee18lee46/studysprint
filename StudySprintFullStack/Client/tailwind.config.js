/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./**/*.razor",        // Blazor pages/components
    "./wwwroot/index.html" // Root HTML file
  ],
  theme: {
    extend: {},
  },
  plugins: [],
};
