import { Alert, Box, Button, Stack, Typography } from '@mui/material'
import { useQuery } from '@tanstack/react-query'
import { apiClient } from '../../services/apiClient'

export function ModuleShell({
  title,
  description,
  apiPath,
}: {
  title: string
  description: string
  apiPath: string
}) {
  const query = useQuery({
    queryKey: ['module-meta', apiPath],
    queryFn: async () => {
      const { data } = await apiClient.get(apiPath)
      return data as { module: string; entities: string[]; status: string }
    },
  })

  return (
    <Stack spacing={2}>
      <Box>
        <Typography variant="h3">{title}</Typography>
        <Typography color="text.secondary">{description}</Typography>
      </Box>

      {query.isLoading && <Alert severity="info">Loading module metadata…</Alert>}
      {query.isError && (
        <Alert
          severity="error"
          action={
            <Button color="inherit" size="small" onClick={() => query.refetch()}>
              Retry
            </Button>
          }
        >
          Could not reach API. Ensure the backend is running.
        </Alert>
      )}
      {query.data && (
        <Alert severity="success">
          Module <strong>{query.data.module}</strong> is scaffolded with entities:{' '}
          {query.data.entities.join(', ')}.
        </Alert>
      )}
    </Stack>
  )
}
