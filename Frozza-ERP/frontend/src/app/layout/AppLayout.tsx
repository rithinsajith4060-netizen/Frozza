import { Outlet, NavLink, useNavigate } from 'react-router-dom'
import {
  AppBar,
  Box,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemText,
  Toolbar,
  Typography,
  Button,
} from '@mui/material'
import MenuIcon from '@mui/icons-material/Menu'
import { useState } from 'react'
import { useAuthStore } from '../auth/authStore'

const drawerWidth = 260

type ModuleLink = { path: string; title: string; description: string }

export function AppLayout({ modules }: { modules: ModuleLink[] }) {
  const [mobileOpen, setMobileOpen] = useState(false)
  const clear = useAuthStore((s) => s.clear)
  const email = useAuthStore((s) => s.email)
  const navigate = useNavigate()

  const drawer = (
    <Box sx={{ p: 2 }}>
      <Typography variant="h5" sx={{ mb: 2, px: 1 }}>
        Frozza
      </Typography>
      <List>
        <ListItemButton component={NavLink} to="/" end>
          <ListItemText primary="Dashboard" />
        </ListItemButton>
        {modules.map((m) => (
          <ListItemButton key={m.path} component={NavLink} to={`/${m.path}`}>
            <ListItemText primary={m.title} secondary={m.description} />
          </ListItemButton>
        ))}
      </List>
    </Box>
  )

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh' }}>
      <AppBar position="fixed" sx={{ zIndex: (t) => t.zIndex.drawer + 1 }}>
        <Toolbar>
          <IconButton color="inherit" edge="start" sx={{ mr: 2, display: { md: 'none' } }} onClick={() => setMobileOpen(!mobileOpen)}>
            <MenuIcon />
          </IconButton>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            Matrix ERP
          </Typography>
          <Typography variant="body2" sx={{ mr: 2, opacity: 0.85 }}>
            {email}
          </Typography>
          <Button
            color="inherit"
            onClick={() => {
              clear()
              navigate('/login')
            }}
          >
            Sign out
          </Button>
        </Toolbar>
      </AppBar>

      <Box component="nav" sx={{ width: { md: drawerWidth }, flexShrink: { md: 0 } }}>
        <Drawer
          variant="temporary"
          open={mobileOpen}
          onClose={() => setMobileOpen(false)}
          ModalProps={{ keepMounted: true }}
          sx={{ display: { xs: 'block', md: 'none' }, '& .MuiDrawer-paper': { width: drawerWidth } }}
        >
          {drawer}
        </Drawer>
        <Drawer
          variant="permanent"
          open
          sx={{ display: { xs: 'none', md: 'block' }, '& .MuiDrawer-paper': { width: drawerWidth, boxSizing: 'border-box' } }}
        >
          {drawer}
        </Drawer>
      </Box>

      <Box component="main" sx={{ flexGrow: 1, p: 3, width: { md: `calc(100% - ${drawerWidth}px)` } }}>
        <Toolbar />
        <Outlet />
      </Box>
    </Box>
  )
}
