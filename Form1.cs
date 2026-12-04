using System.ComponentModel;

namespace Cafeteria
{
    public partial class frmPedidos : Form
    {
        public frmPedidos()
        {
            InitializeComponent();
            listaProductos.Add(new Producto { Nombre = "Café", Precio = 30.00m });
            listaProductos.Add(new Producto { Nombre = "Té", Precio = 25.00m });
            listaProductos.Add(new Producto { Nombre = "Sandwich", Precio = 55.00m });
            listaProductos.Add(new Producto { Nombre = "Galletas", Precio = 20.00m });
            cmbProducto.DataSource = listaProductos;
            dgvPedidos.DataSource = listaPedidos;

            if (cmbProducto.SelectedItem is Producto inicial)
            {
                txtPrecio.Text = inicial.Precio.ToString("C2");
            }

        }

        BindingList<Producto> listaProductos = new BindingList<Producto>();
        BindingList<Pedido> listaPedidos = new BindingList<Pedido>();



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem != null)
            {
                Producto productoSeleccionado = (Producto)cmbProducto.SelectedItem;
                txtPrecio.Text = productoSeleccionado.Precio.ToString("C2");
            }
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
            
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem == null) return;
            Producto producto = (Producto)cmbProducto.SelectedItem;
            int cantidad = (int)numCantidad.Value;
            bool paraLlevar = chkLlevar.Checked;

            decimal subTotal = ((producto.Precio * cantidad) + (paraLlevar ? 5.00m : 0));
            Pedido nuevoPedido = new Pedido
            {
                Producto = producto,
                Cantidad = cantidad,
                ParaLLevar = paraLlevar,
                Subtotal = subTotal
            };
            listaPedidos.Add(nuevoPedido);
            ActualizarTotal();
        }
        public void ActualizarTotal()
        {
            decimal total = 0;
            foreach (Pedido p in listaPedidos)
            {
                total += p.Subtotal;
            }
            lblTotal.Text = $"TOTAL: {total:C2}";
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow != null && dgvPedidos.CurrentRow.DataBoundItem is Pedido pedidoSeleccionado)
            {
                listaPedidos.Remove(pedidoSeleccionado);
                ActualizarTotal();
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
            "¿Está seguro de que desea vaciar la lista de pedidos?",
            "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
           
            if (resultado == DialogResult.Yes)
            {
                listaPedidos.Clear();
                ActualizarTotal();
            }
        }
    }
}
