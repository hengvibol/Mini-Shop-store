using System.Windows.Forms;

namespace NAJA_Food.Factories
{
    public interface IFormFactory
    {
        Form CreateForm(string formType);
    }
}
