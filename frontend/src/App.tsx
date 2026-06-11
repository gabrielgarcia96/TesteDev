import { useCallback, useEffect, useMemo, useState } from 'react'

type ProcessingStatus = 'Pendente' | 'Sucesso' | 'Erro'

type Payment = {
  id: string
  idTransacao: string | null
  idContrato: string | null
  valor: number
  dataPagamento: string
  statusBanco: string | null
  statusProcessamento: ProcessingStatus
  mensagemErro: string | null
  recebidoEm: string
  processadoEm: string | null
}

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5136'
const money = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })
const dateTime = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short',
  timeStyle: 'short',
})

function App() {
  const [payments, setPayments] = useState<Payment[]>([])
  const [status, setStatus] = useState('')
  const [contractId, setContractId] = useState('')
  const [loading, setLoading] = useState(true)
  const [requestError, setRequestError] = useState('')
  const [lastUpdate, setLastUpdate] = useState<Date | null>(null)

  const loadPayments = useCallback(async (showLoading = false) => {
    if (showLoading) setLoading(true)
    const params = new URLSearchParams()
    if (status) params.set('status', status)
    if (contractId.trim()) params.set('id_contrato', contractId.trim())

    try {
      const response = await fetch(`${API_URL}/api/pagamentos?${params}`)
      if (!response.ok) throw new Error('Não foi possível consultar os pagamentos.')
      setPayments(await response.json() as Payment[])
      setLastUpdate(new Date())
      setRequestError('')
    } catch (error) {
      setRequestError(error instanceof Error ? error.message : 'Erro inesperado.')
    } finally {
      setLoading(false)
    }
  }, [contractId, status])

  useEffect(() => {
    void loadPayments(true)
    const interval = window.setInterval(() => void loadPayments(), 5000)
    return () => window.clearInterval(interval)
  }, [loadPayments])

  const summary = useMemo(() => ({
    total: payments.length,
    success: payments.filter((item) => item.statusProcessamento === 'Sucesso').length,
    pending: payments.filter((item) => item.statusProcessamento === 'Pendente').length,
    error: payments.filter((item) => item.statusProcessamento === 'Erro').length,
  }), [payments])

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <a className="brand" href="#top" aria-label="Sabemi início">
          <span className="brand-mark">S</span>
          <span>SABEMI <small>TEC</small></span>
        </a>
        <nav aria-label="Navegação principal">
          <a className="nav-item active" href="#pagamentos">
            <span className="nav-icon">↗</span> Pagamentos
          </a>
          <a className="nav-item" href="#contratos">
            <span className="nav-icon">▤</span> Contratos
          </a>
        </nav>
        <div className="sidebar-footer">
          <span className="live-dot" /> Serviço operacional
        </div>
      </aside>

      <main id="top">
        <header className="topbar">
          <div>
            <p className="eyebrow">OPERAÇÕES · WEBHOOKS</p>
            <h1>Pagamentos recebidos</h1>
          </div>
          <div className="update-info">
            <span className="pulse" />
            {lastUpdate ? `Atualizado às ${lastUpdate.toLocaleTimeString('pt-BR')}` : 'Sincronizando'}
            <button className="refresh-button" onClick={() => void loadPayments(true)} aria-label="Atualizar">
              ↻
            </button>
          </div>
        </header>

        <section className="content" id="pagamentos">
          <div className="summary-grid">
            <SummaryCard label="Eventos exibidos" value={summary.total} tone="neutral" icon="⌁" />
            <SummaryCard label="Processados" value={summary.success} tone="success" icon="✓" />
            <SummaryCard label="Em processamento" value={summary.pending} tone="pending" icon="◷" />
            <SummaryCard label="Com erro" value={summary.error} tone="error" icon="!" />
          </div>

          <section className="panel">
            <div className="panel-heading">
              <div>
                <h2>Log de eventos</h2>
                <p>Monitoramento dos últimos 200 webhooks recebidos.</p>
              </div>
            </div>

            <div className="filters">
              <label>
                <span>ID do contrato</span>
                <div className="input-wrap">
                  <span>⌕</span>
                  <input
                    value={contractId}
                    onChange={(event) => setContractId(event.target.value)}
                    placeholder="Buscar contrato..."
                  />
                </div>
              </label>
              <label>
                <span>Status</span>
                <select value={status} onChange={(event) => setStatus(event.target.value)}>
                  <option value="">Todos os status</option>
                  <option value="Sucesso">Sucesso</option>
                  <option value="Pendente">Pendente</option>
                  <option value="Erro">Erro</option>
                </select>
              </label>
              {(status || contractId) && (
                <button className="clear-button" onClick={() => { setStatus(''); setContractId('') }}>
                  Limpar filtros
                </button>
              )}
            </div>

            {requestError && <div className="connection-error"><strong>Falha de conexão.</strong> {requestError}</div>}

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Transação</th>
                    <th>Contrato</th>
                    <th>Valor</th>
                    <th>Pagamento</th>
                    <th>Retorno do banco</th>
                    <th>Processamento</th>
                  </tr>
                </thead>
                <tbody>
                  {payments.map((payment) => (
                    <tr key={payment.id} className={payment.statusProcessamento === 'Erro' ? 'error-row' : ''}>
                      <td><strong>{payment.idTransacao ?? 'Não informado'}</strong><small>{dateTime.format(new Date(payment.recebidoEm))}</small></td>
                      <td>{payment.idContrato ?? '—'}</td>
                      <td className="money">{money.format(payment.valor)}</td>
                      <td>{payment.dataPagamento.startsWith('0001-') ? '—' : dateTime.format(new Date(payment.dataPagamento))}</td>
                      <td>{payment.statusBanco ?? '—'}</td>
                      <td>
                        <span className={`badge ${payment.statusProcessamento.toLowerCase()}`}>
                          <i /> {payment.statusProcessamento}
                        </span>
                        {payment.mensagemErro && <div className="error-message">⚠ {payment.mensagemErro}</div>}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
              {!loading && payments.length === 0 && (
                <div className="empty-state">
                  <span>◎</span>
                  <h3>Nenhum pagamento encontrado</h3>
                  <p>Os eventos recebidos aparecerão aqui automaticamente.</p>
                </div>
              )}
              {loading && <div className="loading-state">Carregando eventos…</div>}
            </div>
          </section>
        </section>
      </main>
    </div>
  )
}

function SummaryCard({ label, value, tone, icon }: { label: string; value: number; tone: string; icon: string }) {
  return (
    <article className={`summary-card ${tone}`}>
      <div><p>{label}</p><strong>{value}</strong></div>
      <span>{icon}</span>
    </article>
  )
}

export default App
