import api from "./api"; // sua instância do axios

const categoriaService = {
  // GET /api/categorias
  listar: () => api.get("/categorias").then((res) => res.data),

  // GET /api/categorias/{id}
  buscarPorId: (id) => api.get(`/categorias/${id}`).then((res) => res.data),

  // POST /api/categorias (Admin)
  criar: (dados) => api.post("/categorias", dados).then((res) => res.data),

  // PUT /api/categorias/{id} (Admin)
  atualizar: (id, dados) =>
    api.put(`/categorias/${id}`, dados).then((res) => res.data),

  // DELETE /api/categorias/{id} (Admin) — soft delete
  desativar: (id) => api.delete(`/categorias/${id}`).then((res) => res.data),

  ativar: (id) => api.put(`/categorias/${id}/ativar`).then((res) => res.data),
};

export default categoriaService;
