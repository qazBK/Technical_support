namespace teh_support
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool exit = false;
            while (!exit)
            {

                using (var formLogyn = new FormLogin())
                {
                    if (formLogyn.ShowDialog() == DialogResult.OK)
                    {
                        using (var form2 = new FormTasks(formLogyn.CurentUser, formLogyn.IsGoest))
                        {
                            if (form2.ShowDialog() == DialogResult.OK)
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        exit = true;
                    }
                }

            }
        }
    }
}