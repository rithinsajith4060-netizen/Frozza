import {
  Alert,
  Box,
  Button,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from '@mui/material'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { apiClient } from '../../services/apiClient'

type Invoice = {
  id: string
  invoiceNumber: string
  currencyCode: string
  totalAmount: number
  status: string
}

export function InvoicesPage() {
  const qc = useQueryClient()
  const [invoiceNumber, setInvoiceNumber] = useState(`INV-${Date.now().toString().slice(-6)}`)
  const [amount, setAmount] = useState('1500')

  const list = useQuery({
    queryKey: ['invoices'],
    queryFn: async () => {
      const { data } = await apiClient.get<Invoice[]>('/api/finance/invoices')
      return data
    },
  })

  const create = useMutation({
    mutationFn: async () => {
      const subTotal = Number(amount)
      const today = new Date().toISOString().slice(0, 10)
      await apiClient.post('/api/finance/invoices', {
        invoiceNumber,
        customerId: '44444444-4444-4444-4444-444444444444',
        invoiceDate: today,
        dueDate: today,
        currencyCode: 'AED',
        subTotal,
        taxAmount: subTotal * 0.05,
      })
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['invoices'] })
      setInvoiceNumber(`INV-${Date.now().toString().slice(-6)}`)
    },
  })

  const approve = useMutation({
    mutationFn: async (id: string) => {
      await apiClient.post(`/api/finance/invoices/${id}/approve`, { comments: 'Approved from UI' })
    },
    onSuccess: () => qc.invalidateQueries({ queryKey: ['invoices'] }),
  })

  return (
    <Stack spacing={2}>
      <Box>
        <Typography variant="h3">Invoices</Typography>
        <Typography color="text.secondary">
          Demo path: create invoice → workflow start → audit trail → approve.
        </Typography>
      </Box>

      <Stack direction={{ xs: 'column', sm: 'row' }} spacing={1}>
        <TextField label="Invoice #" value={invoiceNumber} onChange={(e) => setInvoiceNumber(e.target.value)} />
        <TextField label="Amount (AED)" value={amount} onChange={(e) => setAmount(e.target.value)} />
        <Button variant="contained" onClick={() => create.mutate()} disabled={create.isPending}>
          Create
        </Button>
      </Stack>

      {list.isError && <Alert severity="error">Failed to load invoices.</Alert>}

      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Number</TableCell>
            <TableCell>Currency</TableCell>
            <TableCell align="right">Total</TableCell>
            <TableCell>Status</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {(list.data ?? []).map((inv) => (
            <TableRow key={inv.id}>
              <TableCell>{inv.invoiceNumber}</TableCell>
              <TableCell>{inv.currencyCode}</TableCell>
              <TableCell align="right">{inv.totalAmount.toFixed(2)}</TableCell>
              <TableCell>{inv.status}</TableCell>
              <TableCell align="right">
                {inv.status !== 'Approved' && (
                  <Button size="small" onClick={() => approve.mutate(inv.id)} disabled={approve.isPending}>
                    Approve
                  </Button>
                )}
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </Stack>
  )
}
