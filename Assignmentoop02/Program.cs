namespace Assignmentoop02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Q01
            #region Q0A
            //a) Identify at least two problems with this design from an encapsulation perspective.
            //Answer:

            //1.The fields Owner and Balance are declared as public,
            //which means they can be modified directly from outside the class without any control or validation.

            /*---------------------------------------------------------------------------------------------------------------*/


            //2.The Withdraw method does not validate the withdrawal amount.

            /*---------------------------------------------------------------------------------------------------------------*/

            //3.There is no protection against setting the balance to invalid values (such as negative numbers) directly from outside the class.
            #endregion

            #region Q0B
            //b) Describe how you would fix this class to follow proper encapsulation principles.
            //Answer:

            //1. Make the fields private instead of public.

            /*******************************************************************************/


            //2.Use public properties to control access to the data.

            /*******************************************************************************/


            //3.Add validation logic inside methods.

            /*******************************************************************************/


            //4.Possibly make Balance read-only from outside the class
            //and modify it only through controlled methods like Deposit and Withdraw.
            #endregion

            #region Q0C
            //c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.

            /*
                Exposing fields directly breaks encapsulation because it allows external code to modify internal data without validation or control.
                This can lead to invalid object states, makes maintenance harder, and reduces flexibility.
                If the internal implementation changes later, all external code that depends on those public fields may break.
             */


            #endregion
            #endregion

            #region Q02
            /*
             * What is the difference between a field and a property in C#?
             * Can a property contain logic? Give an example of a read-only property that returns a calculated value.
             */
            /***************************************************************************************************/

            // Answer:

            /*
             
             * A field is a variable declared inside a class that stores data directly.
              
             * A property provides controlled access to a field using get and set accessors. Properties can include validation or additional logic.
            

             * Yes, a property can contain logic inside its get or set methods.

             */


            //Example : 

            /*
             
            private double price;
                private double taxRate;

                public double TotalPrice
                {
                    get
                    {
                        return price + (price * taxRate);
                    }
                }

             */

            #endregion

            #region Q03
            #region Q0A
            // a) What is this[int index] called? Explain its purpose.
            //Answer:

            /*
             
             this[int index] is called an Indexer.
             
             Its purpose is to allow an object of the class to be accessed like an array using an index.
             It provides a way to define custom behavior when accessing elements using square brackets
             
             */
            #endregion

            #region Q0B
            //b) What happens if someone writes register[10] = "Ali";? How would you make the indexer safer?
            //Answer:

            /*
             
             If register[10] = "Ali"; is executed, it will cause an IndexOutOfRangeException because the array size is only 5.


         To make the indexer safer, we should add validation to check whether the index is within the valid range before accessing the array.
            For example, check that the index is greater than or equal to 0 and less than the array length.
             
             
             */
            #endregion

            #region Q0C
            // c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
            //Answer:

            /*
              
             * Yes, a class can have more than one indexer, as long as they have different parameter types.
             
             * One indexer that accepts an integer index.
              
             * Another indexer that accepts a string (student name) to search and return the student .
              
             * This would be useful when we want to access data in different ways.
             

             */
            #endregion
            #endregion

            #region Q04
            #region Q0A
            //a) What does the static keyword mean on TotalOrders? How is it different from the Item field?

            //Answer:

            /*
             
             * The static keyword means that TotalOrders belongs to the class itself, not to a specific object.
                It is shared among all instances of the class.

            * Item is an instance field, meaning each object of the Order class has its own separate copy of Item.
             
                * TotalOrders is shared by all objects.
             
                * Item is unique for each object.
             
             */

            #endregion

            #region Q0B
            // b) Can a static method inside Order access the Item field directly? Why or why not?

            //Answer:

            /*
              
             * No, a static method cannot access the Item field directly.
             
             * This is because Item is an instance field, and static methods belong to the class, not to a specific object.
                 Since static methods do not have access to a specific instance, they cannot access instance members directly.
                     They can only access static members.
             
             
             */
            #endregion
            #endregion
            #endregion


        }
    }
}
