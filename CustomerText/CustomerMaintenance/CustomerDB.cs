using CustomerMaintenance;

public static class CustomerDB
{
    private const string Dir = @"C:\C#\ch17\customermaintenance\";
    private const string FileName = "CustomerBinary.dat";
    private const string FilePath = Dir + FileName;

    public static void SaveCustomers(List<Customer> customers)
    {
        Directory.CreateDirectory(Dir);
        using var binaryOut = new BinaryWriter(new FileStream(FilePath, FileMode.Create, FileAccess.Write));
        foreach (var c in customers)
        {
            binaryOut.Write(c.FirstName);
            binaryOut.Write(c.LastName);
            binaryOut.Write(c.Email);
        }
    }

    public static List<Customer> GetCustomers()
    {
        var customers = new List<Customer>();
        Directory.CreateDirectory(Dir);

        if (!File.Exists(FilePath) || new FileInfo(FilePath).Length == 0)
            return customers;

        using var binaryIn = new BinaryReader(new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read));

        while (binaryIn.BaseStream.Position < binaryIn.BaseStream.Length)
        {
            try
            {
                var customer = new Customer
                {
                    FirstName = binaryIn.ReadString(),
                    LastName  = binaryIn.ReadString(),
                    Email     = binaryIn.ReadString()
                };
                customers.Add(customer);
            }
            catch (EndOfStreamException)
            {
                // Corrupt or partial trailing record; stop reading to avoid crash.
                break;
            }
        }
        return customers;
    }
}