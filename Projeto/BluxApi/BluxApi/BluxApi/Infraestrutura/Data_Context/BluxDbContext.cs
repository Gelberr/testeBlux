using Microsoft.EntityFrameworkCore;
using BluxApi.Models_Domain.Entities;

namespace BluxApi.Infraestrutura.Data_Context;

/// <summary>
/// Contexto principal do banco de dados da aplicação BluxApi.
/// Herda de DbContext (EF Core) — representa uma sessão com o banco.
/// Responsabilidades:
///   - Mapear as entidades para tabelas
///   - Configurar relacionamentos e índices via Fluent API
///   - Ser o ponto central de acesso a dados (injetado nos serviços via DI)
/// Registrado no Program.cs via AddDbContext&lt;BluxDbContext&gt;(...)
/// </summary>
public class BluxDbContext : DbContext
{
    /// <summary>
    /// Construtor — recebe as opções de configuração via Dependency Injection.
    /// DbContextOptions contém: string de conexão, provider (MySQL, SQL Server, etc.)
    /// e outras configurações definidas no Program.cs.
    /// O ": base(options)" repassa as opções para o DbContext pai do EF Core.
    /// </summary>
    public BluxDbContext(DbContextOptions<BluxDbContext> options) : base(options) { }

    // ── DbSets ────────────────────────────────────────────────────
    // Cada DbSet<T> representa uma tabela no banco de dados.
    // São usados nos serviços para consultar, inserir, atualizar e deletar registros.
    // O EF Core usa esses DbSets para gerar as migrations automaticamente.
    //
    // Exemplos de uso nos serviços:
    //   _context.Equipamentos.ToListAsync()
    //   _context.Categorias.FindAsync(id)
    //   _context.Usuarios.AnyAsync(u => u.UsuarioEmail == email)

    /// <summary>
    /// Tabela de equipamentos — mapeada para "Equipamentos" via [Table] na entidade.
    /// </summary>
    public DbSet<Equipamento> Equipamentos { get; set; }

    /// <summary>
    /// Tabela de categorias — mapeada para "Categorias" via [Table] na entidade.
    /// </summary>
    public DbSet<Categoria> Categorias { get; set; }

    /// <summary>
    /// Tabela de usuários — mapeada para "Usuarios" via [Table] na entidade.
    /// </summary>
    public DbSet<Usuario> Usuarios { get; set; }

    /// <summary>
    /// Configurações avançadas do modelo via Fluent API.
    /// Fluent API tem prioridade sobre Data Annotations quando há conflito.
    /// Usado para configurações que não são possíveis ou não ficam bem via atributos:
    /// índices compostos, restrições, valores padrão, relacionamentos complexos, etc.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Sempre chame base primeiro — garante que configurações internas
        // do EF Core (como convenções padrão) sejam aplicadas antes das customizações
        base.OnModelCreating(modelBuilder);

        // ── Configuração da entidade Usuario ──────────────────────
        modelBuilder.Entity<Usuario>(entity =>
        {
            // Cria um índice único na coluna UsuarioEmail.
            // Efeito no banco: equivale a UNIQUE INDEX (UsuarioEmail)
            //
            // Por que não usar [Index] ou [Column(unique)] na entidade?
            // Fluent API é mais explícita, testável e centralizada —
            // todas as regras de banco ficam aqui, não espalhadas nas entidades.
            //
            // Benefícios:
            //   ✅ Garante unicidade no nível do banco (não só na aplicação)
            //   ✅ Melhora performance de buscas por e-mail (B-tree index)
            //   ✅ Segunda camada de proteção além do AnyAsync() no serviço
            entity.HasIndex(u => u.UsuarioEmail).IsUnique();
        });

        // ── Sugestões de expansão futura ──────────────────────────
        //
        // 1. Índice único no número de série do equipamento:
        //    modelBuilder.Entity<Equipamento>()
        //        .HasIndex(e => e.EquipamentoNumeroSerie).IsUnique();
        //
        // 2. Valor padrão de DataCadastro no banco (mais confiável que DateTime.UtcNow na app):
        //    modelBuilder.Entity<Equipamento>()
        //        .Property(e => e.EquipamentoDataCadastro)
        //        .HasDefaultValueSql("NOW()");
        //
        // 3. Soft delete global via Query Filter (filtra automaticamente excluídos):
        //    modelBuilder.Entity<Equipamento>()
        //        .HasQueryFilter(e => e.EquipamentoDataExclusao == null);
        //    modelBuilder.Entity<Usuario>()
        //        .HasQueryFilter(u => u.DataExclusao == null);
    }
}
