import { Alert, Box, Button, Stack, Typography } from '@mui/material'
import { Link as RouterLink } from 'react-router-dom'
import { useAuthStore } from '../../app/auth/authStore'

export function DashboardPage() {
  const tenantId = useAuthStore((s) => s.tenantId)
  const companyId = useAuthStore((s) => s.companyId)

  return (
    <Stack spacing={3}>
      <Box>
        <Typography variant="h3">Operations hub</Typography>
        <Typography color="text.secondary">
          Multi-company ERP shell with Control DB tenancy, RBAC claims, workflow, and audit ready.
        </Typography>
      </Box>

      <Alert severity="info">
        Tenant <strong>{tenantId}</strong> · Company <strong>{companyId}</strong>
      </Alert>

      <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
        <Button component={RouterLink} to="/finance/invoices" variant="contained">
          Finance invoices
        </Button>
        <Button component={RouterLink} to="/procurement" variant="outlined">
          Procurement
        </Button>
        <Button component={RouterLink} to="/inventory" variant="outlined">
          Inventory
        </Button>
        <Button component={RouterLink} to="/hrms" variant="outlined">
          HRMS
        </Button>
      </Box>
    </Stack>
  )
}
