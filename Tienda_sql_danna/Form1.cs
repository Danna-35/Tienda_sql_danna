using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tienda_sql_danna
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void clientesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.clientesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.tiendaDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'tiendaDataSet.Clientes' table. You can move, or remove it, as needed.
            this.clientesTableAdapter.Fill(this.tiendaDataSet.Clientes);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validar que los cuadros de texto (textBox) no estén vacíos
                // Cambié label2 y label3 por textBox2 y textBox3 (los cuadros blancos de Nombre y Apellido)
                if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Por favor, complete los campos obligatorios (Nombre y Apellido).", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Convertir la edad a número (textBox4 es el cuadro de la Edad)
                int edad = 0;
                if (!string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    if (!int.TryParse(textBox4.Text, out edad))
                    {
                        MessageBox.Show("Por favor, ingrese una edad válida (solo números).", "Error de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // 3. Insertar los datos en la base de datos
                // Primero convertimos el texto de textBox1 a número para el idCliente
                int idCliente = 0;
                if (!int.TryParse(textBox1.Text, out idCliente))
                {
                    MessageBox.Show("Por favor, ingrese un ID de cliente válido (solo números).", "Error de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ahora sí, llamamos al método Insert con los 4 datos en el orden correcto
                this.clientesTableAdapter.Insert(idCliente, textBox2.Text.Trim(), textBox3.Text.Trim(), edad);

                // 4. Recargar la tabla 'Clientes' (con C mayúscula) para ver los cambios en el DataGridView
                this.clientesTableAdapter.Fill(this.tiendaDataSet.Clientes);

                // 5. Limpiar los campos para un nuevo registro
                LimpiarCampos();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para limpiar los cuadros de texto
        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Focus(); // Pone el cursor listo en el primer campo (ID)
        }

        private void button2_Click(object sender, EventArgs e)

        {
            try
            {
                // 1. Validar que el campo del ID (textBox1) no esté vacío
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Por favor, ingrese el ID del cliente que desea eliminar.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                // 2. Convertir el ID a número
                int idCliente = 0;
                if (!int.TryParse(textBox1.Text, out idCliente))
                {
                    MessageBox.Show("El ID debe ser un número válido.", "Error de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                // 3. Buscar el registro en el DataSet local para obtener sus datos reales
                // Buscamos la fila correspondiente al ID ingresado
                var filaCliente = this.tiendaDataSet.Clientes.FindByIdCliente(idCliente);

                if (filaCliente == null)
                {
                    MessageBox.Show("No se encontró ningún cliente con el ID especificado.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 4. Preguntar al usuario por seguridad, mostrando el nombre de la persona que se va a borrar
                DialogResult resultado = MessageBox.Show($"¿Está seguro de que desea eliminar al cliente {filaCliente.Nombre} {filaCliente.Apellido} (ID: {idCliente})?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Extraemos los valores originales guardados en la base de datos
                    string nombreOriginal = filaCliente.Nombre;
                    string apellidoOriginal = filaCliente.Apellido;
                    int edadOriginal = filaCliente.IsEdadNull() ? 0 : filaCliente.Edad;

                    // 5. Ejecutar la eliminación pasando los datos exactos que requiere el TableAdapter
                    this.clientesTableAdapter.Delete(idCliente, nombreOriginal, apellidoOriginal, edadOriginal);

                    // 6. Recargar el DataGridView para actualizar la lista en pantalla inmediatamente
                    this.clientesTableAdapter.Fill(this.tiendaDataSet.Clientes);

                    // 7. Limpiar los cuadros de texto
                    LimpiarCampos();

                    MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        {
            try
            {
                // 1. Volver a cargar los datos desde la base de datos al DataSet
                this.clientesTableAdapter.Fill(this.tiendaDataSet.Clientes);

                // 2. Limpiar todos los TextBox usando el método que ya creamos
                LimpiarCampos();

                MessageBox.Show("Datos actualizados correctamente.", "Refrescado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al refrescar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }
}


