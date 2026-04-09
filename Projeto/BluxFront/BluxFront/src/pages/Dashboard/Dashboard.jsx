import { useEffect, useState } from "react";
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  Legend,
} from "recharts";
import "./Dashboard.css";

// Serviço que busca os dados do dashboard via API
import { getDashboardStats } from "../../services/dashboardService";

const Dashboard = () => {
  // Estado que armazena os cards de resumo (totais)
  const [stats, setStats] = useState({
    total: 0,
    ativos: 0,
    inativos: 0,
    emManutencao: 0,
    categorias: 0,
  });

  // Estado que armazena os dados para o gráfico de barras
  const [chartData, setChartData] = useState([]);

  // Estado de carregamento — exibe feedback visual enquanto busca os dados
  const [loading, setLoading] = useState(true);

  // Estado de erro — exibe mensagem caso a requisição falhe
  const [error, setError] = useState(null);

  // Busca os dados da API ao montar o componente
  useEffect(() => {
    const fetchData = async () => {
      try {
        setLoading(true);

        // Chama o serviço que faz a requisição ao backend
        const data = await getDashboardStats();

        // Atualiza os cards com os totais retornados
        setStats({
          total: data.total,
          ativos: data.ativos,
          inativos: data.inativos,
          emManutencao: data.emManutencao,
          categorias: data.categorias,
        });

        // Atualiza os dados do gráfico (array de { categoria, quantidade })
        setChartData(data.porCategoria);
      } catch (err) {
        // Captura erros de rede ou do servidor
        setError("Erro ao carregar os dados do dashboard.");
        console.error(err);
      } finally {
        // Remove o estado de loading independente do resultado
        setLoading(false);
      }
    };

    fetchData();
  }, []); // [] = executa apenas uma vez ao montar

  // Exibe mensagem de carregamento enquanto os dados não chegaram
  if (loading) return <p className="dashboard-loading">Carregando...</p>;

  // Exibe mensagem de erro caso a requisição tenha falhado
  if (error) return <p className="dashboard-error">{error}</p>;

  return (
    <div className="dashboard">
      <h1 className="dashboard-title">Dashboard</h1>

      {/* ===== SEÇÃO DE CARDS DE RESUMO ===== */}
      <div className="dashboard-cards">
        {/* Card: Total de equipamentos */}
        <div className="card card-total">
          <span className="card-icon">🖥️</span>
          <div className="card-info">
            <p className="card-label">Total de Equipamentos</p>
            <p className="card-value">{stats.total}</p>
          </div>
        </div>

        {/* Card: Equipamentos ativos */}
        <div className="card card-ativo">
          <span className="card-icon">✅</span>
          <div className="card-info">
            <p className="card-label">Ativos</p>
            <p className="card-value">{stats.ativos}</p>
          </div>
        </div>

        {/* Card: Equipamentos inativos */}
        <div className="card card-inativo">
          <span className="card-icon">⛔</span>
          <div className="card-info">
            <p className="card-label">Inativos</p>
            <p className="card-value">{stats.inativos}</p>
          </div>
        </div>

        {/* Card: Equipamentos em manutenção */}
        <div className="card card-manutencao">
          <span className="card-icon">🔧</span>
          <div className="card-info">
            <p className="card-label">Em Manutenção</p>
            <p className="card-value">{stats.emManutencao}</p>
          </div>
        </div>

        {/* Card: Categorias cadastradas */}
        <div className="card card-categoria">
          <span className="card-icon">🗂️</span>
          <div className="card-info">
            <p className="card-label">Categorias</p>
            <p className="card-value">{stats.categorias}</p>
          </div>
        </div>
      </div>

      {/* ===== SEÇÃO DO GRÁFICO ===== */}
      <div className="dashboard-chart">
        <h2 className="chart-title">Equipamentos por Categoria</h2>

        {/* ResponsiveContainer faz o gráfico se adaptar ao tamanho do pai */}
        <ResponsiveContainer width="100%" height={350}>
          <BarChart
            data={chartData} // dados vindos da API: [{ categoria: "...", quantidade: N }]
            margin={{ top: 10, right: 30, left: 0, bottom: 60 }}
          >
            {/* Grade de fundo do gráfico */}
            <CartesianGrid strokeDasharray="3 3" />

            {/* Eixo X: exibe o nome da categoria, rotacionado para melhor leitura */}
            <XAxis
              dataKey="categoria"
              angle={-35}
              textAnchor="end"
              interval={0}
              tick={{ fontSize: 12 }}
            />

            {/* Eixo Y: exibe a quantidade, apenas números inteiros */}
            <YAxis allowDecimals={false} />

            {/* Tooltip: exibe detalhes ao passar o mouse sobre a barra */}
            <Tooltip />

            {/* Legenda do gráfico */}
            <Legend verticalAlign="top" />

            {/* Barra principal representando a quantidade por categoria */}
            <Bar
              dataKey="quantidade"
              name="Equipamentos"
              fill="#4f46e5"
              radius={[6, 6, 0, 0]} // bordas arredondadas no topo
            />
          </BarChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
};

export default Dashboard;
