import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Alert, Box, Button, Paper, Stack, TextField, Typography } from '@mui/material'
import { issueDevToken } from '../../services/authService'
import { useAuthStore } from './authStore'

export function LoginPage() {
  const navigate = useNavigate()
  const setSession = useAuthStore((s) => s.setSession)
  const [email, setEmail] = useState('admin@frozza.local')
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)

  async function onLogin() {
    setLoading(true)
    setError(null)
    try {
      const result = await issueDevToken(email)
      setSession({
        token: result.access_token,
        tenantId: result.tenantId,
        companyId: result.companyId,
        email,
      })
      navigate('/')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Login failed')
    } finally {
      setLoading(false)
    }
  }

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'grid',
        placeItems: 'center',
        background:
          'radial-gradient(circle at 10% 20%, #d9e8ef 0%, transparent 40%), radial-gradient(circle at 90% 10%, #f3d9c8 0%, transparent 35%), linear-gradient(160deg, #0B3A53 0%, #164E67 45%, #1F6B84 100%)',
        p: 2,
      }}
    >
      <Paper sx={{ width: '100%', maxWidth: 420, p: 4 }}>
        <Stack spacing={2}>
          <Typography variant="h4">Frozza</Typography>
          <Typography color="text.secondary">
            Matrix ERP — sign in with a local development token. Production will use Entra ID / OIDC.
          </Typography>
          <TextField label="Email" value={email} onChange={(e) => setEmail(e.target.value)} fullWidth />
          {error && <Alert severity="error">{error}</Alert>}
          <Button variant="contained" size="large" onClick={onLogin} disabled={loading}>
            {loading ? 'Signing in…' : 'Continue'}
          </Button>
        </Stack>
      </Paper>
    </Box>
  )
}
