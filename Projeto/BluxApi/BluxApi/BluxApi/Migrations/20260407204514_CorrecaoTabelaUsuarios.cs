using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BluxApi.Migrations
{
    /// <inheritdoc />
    public partial class CorrecaoTabelaUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioToken",
                table: "Usuarios");

            migrationBuilder.RenameColumn(
                name: "UsuarioTokenExpiracao",
                table: "Usuarios",
                newName: "TokenRedefinicaoExpiracao");

            migrationBuilder.RenameColumn(
                name: "Tipo",
                table: "Equipamentos",
                newName: "EquipamentoTipo");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Equipamentos",
                newName: "EquipamentoStatus");

            migrationBuilder.RenameColumn(
                name: "NumeroSerie",
                table: "Equipamentos",
                newName: "EquipamentoNumeroSerie");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Equipamentos",
                newName: "EquipamentoNome");

            migrationBuilder.RenameColumn(
                name: "ImagemUrl",
                table: "Equipamentos",
                newName: "EquipamentoImagemUrl");

            migrationBuilder.RenameColumn(
                name: "DataExclusao",
                table: "Equipamentos",
                newName: "EquipamentoDataExclusao");

            migrationBuilder.RenameColumn(
                name: "DataCadastro",
                table: "Equipamentos",
                newName: "EquipamentoDataCadastro");

            migrationBuilder.RenameColumn(
                name: "DataAquisicao",
                table: "Equipamentos",
                newName: "EquipamentoDataAquisicao");

            migrationBuilder.RenameColumn(
                name: "DataAlteracao",
                table: "Equipamentos",
                newName: "EquipamentoDataAlteracao");

            migrationBuilder.RenameColumn(
                name: "StatusCategoria",
                table: "Categorias",
                newName: "CategoriaStatus");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Categorias",
                newName: "CategoriaNome");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioSenha",
                table: "Usuarios",
                type: "varchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioRole",
                table: "Usuarios",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAlteracao",
                table: "Usuarios",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataExclusao",
                table: "Usuarios",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenRedefinicaoSenha",
                table: "Usuarios",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataAlteracao",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "DataExclusao",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "TokenRedefinicaoSenha",
                table: "Usuarios");

            migrationBuilder.RenameColumn(
                name: "TokenRedefinicaoExpiracao",
                table: "Usuarios",
                newName: "UsuarioTokenExpiracao");

            migrationBuilder.RenameColumn(
                name: "EquipamentoTipo",
                table: "Equipamentos",
                newName: "Tipo");

            migrationBuilder.RenameColumn(
                name: "EquipamentoStatus",
                table: "Equipamentos",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "EquipamentoNumeroSerie",
                table: "Equipamentos",
                newName: "NumeroSerie");

            migrationBuilder.RenameColumn(
                name: "EquipamentoNome",
                table: "Equipamentos",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "EquipamentoImagemUrl",
                table: "Equipamentos",
                newName: "ImagemUrl");

            migrationBuilder.RenameColumn(
                name: "EquipamentoDataExclusao",
                table: "Equipamentos",
                newName: "DataExclusao");

            migrationBuilder.RenameColumn(
                name: "EquipamentoDataCadastro",
                table: "Equipamentos",
                newName: "DataCadastro");

            migrationBuilder.RenameColumn(
                name: "EquipamentoDataAquisicao",
                table: "Equipamentos",
                newName: "DataAquisicao");

            migrationBuilder.RenameColumn(
                name: "EquipamentoDataAlteracao",
                table: "Equipamentos",
                newName: "DataAlteracao");

            migrationBuilder.RenameColumn(
                name: "CategoriaStatus",
                table: "Categorias",
                newName: "StatusCategoria");

            migrationBuilder.RenameColumn(
                name: "CategoriaNome",
                table: "Categorias",
                newName: "Nome");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioSenha",
                table: "Usuarios",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(60)",
                oldMaxLength: 60)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioRole",
                table: "Usuarios",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "UsuarioToken",
                table: "Usuarios",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
