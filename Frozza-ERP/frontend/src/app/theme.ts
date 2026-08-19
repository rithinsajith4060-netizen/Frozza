import { createTheme } from '@mui/material/styles'

export const frozzaTheme = createTheme({
  palette: {
    mode: 'light',
    primary: { main: '#0B3A53' },
    secondary: { main: '#C45C26' },
    background: { default: '#F3F6F8', paper: '#FFFFFF' },
    text: { primary: '#102A36', secondary: '#4A6572' },
  },
  typography: {
    fontFamily: '"IBM Plex Sans", sans-serif',
    h1: { fontFamily: '"Source Serif 4", serif', fontWeight: 700 },
    h2: { fontFamily: '"Source Serif 4", serif', fontWeight: 700 },
    h3: { fontFamily: '"Source Serif 4", serif', fontWeight: 600 },
    h4: { fontFamily: '"Source Serif 4", serif', fontWeight: 600 },
    button: { textTransform: 'none', fontWeight: 600 },
  },
  shape: { borderRadius: 10 },
})
