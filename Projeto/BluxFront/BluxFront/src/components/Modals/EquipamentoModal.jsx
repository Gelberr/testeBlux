import { useEffect, useState } from "react";
import categoriaService from "../../services/categoriaService";

import {
  criarEquipamento,
  editarEquipamento,
} from "../../services/equipamentoService";

const STATUS_OPTIONS = [
  { value: 0, label: "Inativo" },
  { value: 1, label: "Ativo" },
  { value: 2, label: "Manutenção" },
];

const FORM_INICIAL = {
  equipamentoNome: "",
  equipamentoTipo: "",
  equipamentoNumeroSerie: "",
  equipamentoDataAquisicao: "",
  equipamentoStatus: 1,
  equipamentoImagemUrl: "",
  categoriaId: "",
};

export default function EquipamentoModal({ equipamento, onClose, onSucesso }) {
  const editando = !!equipamento;

  const [form, setForm] = useState(FORM_INICIAL);
  const [categorias, setCategorias] = useState([]);
  const [erro, setErro] = useState("");
  const [salvando, setSalvando] = useState(false);

  // ── Carrega categorias ativas ──────────────────────────────────
  useEffect(() => {
    const carregarCategorias = async () => {
      try {
        const data = await categoriaService.listar();
        setCategorias(data.filter((c) => c.categoriaStatus === "Ativo"));
      } catch {
        setErro("Erro ao carregar categorias.");
      }
    };
    carregarCategorias();
  }, []);

  // ── Preenche o form ao editar ──────────────────────────────────
  useEffect(() => {
    if (editando) {
      // Converte status string → number para o select funcionar corretamente
      const statusMap = { Inativo: 0, Ativo: 1, Manutencao: 2 };
      setForm({
        equipamentoNome: equipamento.equipamentoNome || "",
        equipamentoTipo: equipamento.equipamentoTipo || "",
        equipamentoNumeroSerie: equipamento.equipamentoNumeroSerie || "",
        equipamentoDataAquisicao: equipamento.equipamentoDataAquisicao
          ? equipamento.equipamentoDataAquisicao.split("T")[0]
          : "",
        equipamentoStatus: statusMap[equipamento.equipamentoStatus] ?? 1,
        equipamentoImagemUrl: equipamento.equipamentoImagemUrl || "",
        categoriaId: equipamento.categoriaId ?? "",
      });
    }
  }, [editando, equipamento]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
    setErro("");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErro("");

    // ── Validações básicas no front ────────────────────────────
    if (!form.equipamentoNome.trim()) return setErro("Nome é obrigatório.");
    if (!form.equipamentoTipo.trim()) return setErro("Tipo é obrigatório.");
    if (!form.equipamentoNumeroSerie.trim())
      return setErro("Número de série é obrigatório.");
    if (!form.categoriaId) return setErro("Selecione uma categoria.");

    const payload = {
      equipamentoNome: form.equipamentoNome.trim(),
      equipamentoTipo: form.equipamentoTipo.trim(),
      equipamentoNumeroSerie: form.equipamentoNumeroSerie.trim(),
      equipamentoDataAquisicao: form.equipamentoDataAquisicao || null,
      equipamentoStatus: Number(form.equipamentoStatus),
      equipamentoImagemUrl: form.equipamentoImagemUrl.trim() || null,
      categoriaId:
        Number(form.categoriaId) !== "" ? Number(form.categoriaId) : null, // ✅ nunca manda 0
    };

    console.log("📦 Payload enviado:", JSON.stringify(payload, null, 2));

    try {
      setSalvando(true);
      if (editando) {
        await editarEquipamento(equipamento.equipamentoId, payload);
      } else {
        await criarEquipamento(payload);
      }
      onSucesso();
    } catch (err) {
      console.error("❌ Erro completo:", err.response); // ← adicione isso
      const msg =
        err.response?.data?.mensagem ||
        "Erro ao salvar equipamento. Tente novamente.";
      setErro(msg);
    } finally {
      setSalvando(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div
        className="modal-content modal-lg"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Header */}
        <div className="modal-header">
          <h3>{editando ? "Editar Equipamento" : "Novo Equipamento"}</h3>
          <button className="modal-close" onClick={onClose}>
            &times;
          </button>
        </div>

        {/* Form */}
        <form onSubmit={handleSubmit} className="modal-body">
          {erro && <div className="alert alert-danger">{erro}</div>}

          <div className="form-grid-2">
            {/* Nome */}
            <div className="form-group">
              <label>
                Nome <span className="obrigatorio">*</span>
              </label>
              <input
                type="text"
                name="equipamentoNome"
                value={form.equipamentoNome}
                onChange={handleChange}
                maxLength={100}
                placeholder="Ex: Notebook Dell XPS 15"
              />
            </div>

            {/* Tipo */}
            <div className="form-group">
              <label>
                Tipo <span className="obrigatorio">*</span>
              </label>
              <input
                type="text"
                name="equipamentoTipo"
                value={form.equipamentoTipo}
                onChange={handleChange}
                maxLength={100}
                placeholder="Ex: Notebook"
              />
            </div>

            {/* Número de Série */}
            <div className="form-group">
              <label>
                Número de Série <span className="obrigatorio">*</span>
              </label>
              <input
                type="text"
                name="equipamentoNumeroSerie"
                value={form.equipamentoNumeroSerie}
                onChange={handleChange}
                maxLength={100}
                placeholder="Ex: SN-2024-00123"
              />
            </div>

            {/* Data de Aquisição */}
            <div className="form-group">
              <label>Data de Aquisição</label>
              <input
                type="date"
                name="equipamentoDataAquisicao"
                value={form.equipamentoDataAquisicao}
                onChange={handleChange}
              />
            </div>

            {/* Categoria */}
            <div className="form-group">
              <label>
                Categoria <span className="obrigatorio">*</span>
              </label>
              <select
                name="categoriaId"
                value={form.categoriaId}
                onChange={handleChange}
              >
                <option value="">Selecione...</option>
                {categorias.map((c) => (
                  <option key={c.categoriaId} value={c.categoriaId}>
                    {c.categoriaNome}
                  </option>
                ))}
              </select>
            </div>

            {/* Status */}
            <div className="form-group">
              <label>Status</label>
              <select
                name="equipamentoStatus"
                value={form.equipamentoStatus}
                onChange={handleChange}
              >
                {STATUS_OPTIONS.map((s) => (
                  <option key={s.value} value={s.value}>
                    {s.label}
                  </option>
                ))}
              </select>
            </div>

            {/* URL da Imagem — full width */}
            <div className="form-group form-group-full">
              <label>URL da Imagem</label>
              <input
                type="text"
                name="equipamentoImagemUrl"
                value={form.equipamentoImagemUrl}
                onChange={handleChange}
                maxLength={500}
                placeholder="https://exemplo.com/imagem.jpg"
              />
            </div>
          </div>

          {/* Footer */}
          <div className="modal-footer">
            <button
              type="button"
              className="btn btn-secondary"
              onClick={onClose}
            >
              Cancelar
            </button>
            <button
              type="submit"
              className="btn btn-primary"
              disabled={salvando}
            >
              {salvando ? "Salvando..." : editando ? "Salvar" : "Cadastrar"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
