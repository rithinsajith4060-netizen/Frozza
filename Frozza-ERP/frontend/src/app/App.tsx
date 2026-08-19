import { Navigate, Route, Routes } from 'react-router-dom'
import { AppLayout } from './layout/AppLayout'
import { LoginPage } from './auth/LoginPage'
import { DashboardPage } from '../modules/dashboard/DashboardPage'
import { ModuleShell } from '../modules/shared/ModuleShell'
import { InvoicesPage } from '../modules/finance/InvoicesPage'
import { useAuthStore } from './auth/authStore'

const modules = [
  { path: 'finance', title: 'Finance', description: 'GL, AP/AR, invoices, treasury' },
  { path: 'procurement', title: 'Procurement', description: 'PR, RFQ, PO, suppliers' },
  { path: 'inventory', title: 'Inventory', description: 'Warehouses, stock, barcodes' },
  { path: 'sales', title: 'Sales', description: 'Quotes, orders, deliveries' },
  { path: 'crm', title: 'CRM', description: 'Leads, opportunities, 360 view' },
  { path: 'manufacturing', title: 'Manufacturing', description: 'BOM, MRP, work orders' },
  { path: 'hrms', title: 'HRMS', description: 'Employees, payroll, leave' },
  { path: 'projects', title: 'Projects', description: 'Plans, costing, timesheets' },
  { path: 'service', title: 'Service', description: 'Field service & AMC' },
  { path: 'assets', title: 'Assets', description: 'Lifecycle & maintenance' },
  { path: 'quality', title: 'Quality', description: 'Inspections, NCR, CAPA' },
  { path: 'pos', title: 'Retail & POS', description: 'Stores, registers, loyalty' },
  { path: 'reports', title: 'Reports', description: 'KPI dashboards & BI' },
]

function Protected({ children }: { children: React.ReactNode }) {
  const token = useAuthStore((s) => s.token)
  if (!token) return <Navigate to="/login" replace />
  return <>{children}</>
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route
        path="/"
        element={
          <Protected>
            <AppLayout modules={modules} />
          </Protected>
        }
      >
        <Route index element={<DashboardPage />} />
        <Route path="finance/invoices" element={<InvoicesPage />} />
        {modules.map((m) => (
          <Route
            key={m.path}
            path={m.path}
            element={<ModuleShell title={m.title} description={m.description} apiPath={`/api/${m.path === 'reports' ? 'reports' : m.path}/meta`} />}
          />
        ))}
      </Route>
    </Routes>
  )
}
