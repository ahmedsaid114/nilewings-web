/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      colors: {
        navy: { DEFAULT: '#0D3B66', deep: '#0A2E4F', soft: '#1B4E7E' },
        sky: { DEFAULT: '#89C2D9', soft: '#DCE9F2', tint: '#EDF4F9' },
        sand: { DEFAULT: '#E8D1B5', soft: '#FBF3E7', line: '#EFE2D0' },
        terracotta: { DEFAULT: '#D47A45', deep: '#B96434', soft: '#FBEDE4' },
        ink: { DEFAULT: '#1B2733', muted: '#64748B', faint: '#94A3B8' },
        line: '#E2E8F0',
      },
      fontFamily: {
        sans: ['Inter', 'ui-sans-serif', 'system-ui', 'Segoe UI', 'sans-serif'],
      },
      letterSpacing: { label: '0.08em', wide2: '0.14em' },
      boxShadow: {
        card: '0 1px 2px rgba(13,59,102,0.04), 0 1px 3px rgba(13,59,102,0.06)',
      },
    },
  },
  plugins: [],
}
