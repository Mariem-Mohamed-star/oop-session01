namespace OOP_Session01;
class Program
{
    static void Main(string[] args)
    {
        #region Q1
        //a-the first variable does not affect beacause struct is a value type

        //b-the first object affected because object is a refrence type
        #endregion

        #region Q2
        //a-all fields are accessable so anyone can access sensitive data and modify it, There is no validation so user can enter invalid input,
        //there is no safe way to update the data using getter and setter

        //b-We can control the accessability of each data , if we want it to be assigned only once , to be read only , to be write only or
        //to be read and write and add validation .
        //DeliviryFee can be read only and assigned depend on the weight without user interference.
        //weight can be read only and assigned only once .
        //Description can be read and write .
        #endregion

        //#region Q3
        //DeliveryAddress FirstAdress = new DeliveryAddress();
        //DeliveryAddress SecondAdress = FirstAdress;
        //SecondAdress.City = "Cairo";
        //Console.WriteLine($"First adress: {FirstAdress.GetFullAddress()}");
        //Console.WriteLine($"Second adress: {SecondAdress.GetFullAddress()}");
        //#endregion

        #region Q6
        
        #endregion

    }
}