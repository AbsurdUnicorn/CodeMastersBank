Link to Kanban-board: https://trello.com/b/jlw7osPi/code-masters-💻
Link to UML: https://lucid.app/lucidchart/af10c5d4-1bfd-431f-a7c4-0e0ae18bd4ff/edit?invitationId=inv_b0324666-2b28-47c4-bf84-6225790759a2&page=0_0#


[ReadMe.md](https://github.com/user-attachments/files/36280593/ReadMe.md)
# CodeMastersBank



### 1\. Project Overview



We are the CodeMasters team and together we have developed a system that simulates a Bank with the help of Object-Oriented Programming. Our bank is built upon several classes, each with its own features like bank login, customer and admin menus, money transfer and loans. We have built the classes so that they work together and are able to communicate by sending objects containing relevant data. Some of the classes depend on others in varying degrees and including all the classes has been important for ensuring that all the parts, together, can create a functional bank simulator.



### 

### 2\. Features





**User authentication:** this feature makes it possible for the user to log in to the bank by entering their username and pin code. There is also a feature handling incorrect log in credentials with a cap of three.



**Account management:** this feature is for creating bank accounts, viewing account information like account name, account number and balance.



**Money transfer:** After a user has created a bank account the user gets able to make money transfers to other bank accounts by entering recipient’s account number and amount, they want to transfer.



**Loans:** After the user has created a log in and bank account, they also get the option to take loans directly from the bank. The maximum loan amount is based on the users account balance, and the bank only accept loan amounts five times of the users available account balance.



**Transaction history:** Both admins and customers can use this feature and makes it possible for the customer to view their own bank transactions and admins to view a consolidated list of transactions. The transaction types include money transfers, loans, deposits and withdrawals.



**Administration:** Administration for admins grants them the authority to modify, view, add and remove user accounts.



**Currency Exchange:** Currency exchange is a feature for administrators to update and manage exchange rates between different currencies, such as USD, EUR and SEK. This enables the system to convert amounts between currencies.



### 

### 3\. Technologies

#### 

#### Our bank project was made possible with:



**C#** - as programming language.

**.NET 10** - as framework when making this project.

**Object-Oriented Programming (OOP)** – OOP was used for building the structure of the banking system.

**Git and GitHub** - Made it possible to share our code and ideas with our group and putting our parts together to a complete project.

**Visual Studio and VS Code** – Was used as development environment for writing code and putting parts together.



### 

### 4\. Project Structure



#### Class organization



As a total we had fourteen classes with their own functions and responsibilities, when we put the project together, with some of the classes collaborating with one another. Some of the classes have important relationships with one another and are particularly dependent on each other to function correctly.



In addition to this, there are a few class groups that are important to mention, as these groups together form the structure of the banking system and has a close relationship.



These four classes groups can be categorized as user management, banking, transactions, and supporting functionality.



**User management:** User, Customer, and Admin.

**Banking:** Bank, BankAccount, SavingsAccount, and BankAccountRegistry.

**Transactions:** Transfer, TransferProcessor and TransactionHistory.

**Supporting functionality:** Menu, ExchangeRate, and Loan.





### 5\. Classes and Responsibilities



Working with classes made it easier to build the project, as each class had its own specific area of responsibility – making it simpler to understand and work with. Without clearly defined areas of responsibility, the classes would have ended up implementing functions spanning various domains, giving them an unclear purpose.





##### User



The User class is an abstract base class that manages variables such as username, PIN, user ID, failed attempts, and a Boolean indicating whether the account is locked. The class also includes two methods: CheckPincode(), which returns a Boolean indicating whether the PIN input is correct, and LogIn(), which also returns a Boolean to confirm that the login was successful. Since This is a base class and the Customer and Admin inherit from it, these classes inherit these variables from User.



##### 

##### Admin



Admin inherits from User and inherits the properties and fields of User, as well as its own methods that allow the account to manage, view, and locate user accounts. Furthermore, Admin Class includes methods such as UpdateExchangeRate(), and ViewTransactionHistory(), which update exchange rates and display transaction history.



##### 

##### Customer



The Customer class also inherits from User and has its own methods that allow the customer to manage their accounts, transfer money, take out loans, and view transaction history.





##### 

##### Bank



The Bank class is one of the most important classes and handles four major areas of responsibility. These four areas are:



###### User management

User management by consolidating all users within the bank into a single, shared list.



###### Authentication

Authentication is the responsibility of handling logins and verifying that the user’s login credentials are correct.



###### Bank Account registry

The bank is responsible for creating a new instance of BankAccountRegistry, which includes a shared list of bank accounts, generating a new account number when an account is created, and verifying that the account number is not already in use.



###### Bank operations

This part ensures that a loan can be processed, handles bank sessions, and manages interest rates.







##### BankAccount



This class represents a bank account that allows the user to view the balance, make deposits and withdrawals, and access general account information.



##### 

##### SavingsAccount



The class inherits from BankAccount, represents the user’s savings account, and has functions similar to those of BankAccount.



##### 

##### BankAccountRegistry



The class contains a shared list of all the bank’s users bank accounts and includes functions such as generating account numbers.



##### 

##### Transfer



The class represents transfers and information about each transfer.



##### 

##### TransferProcessor



The class handles transfers by receiving transfer objects, placing them into a queue, and forwarding them after a certain amount of time.



##### 

##### TransactionsHistory



The class is responsible for maintaining a transaction history by storing transactions in a list that can subsequently be displayed.



##### 

##### Menu



Repsonsible for the bank’s menus, such as the admin menu and customer menu, which help users navigate.



##### ExchangeRate



The class is responsible for enabling the updating of currencies and exchange rates.



##### Loan



The class is responsible for enabling users to take out bank loans, calculating the maximum possible loan amount, and managing loan functions.



##### Program



Initializes the banking application by creating and entry point through Main.





### 

### 6\. Class Relationships



**Inheritance:** In our banking application, inheritance is implemented via the User class, with Admin and Customer inheriting from User. Additionally SavingsAccount inherits from BankAccount.





**Customer and BankAccount:** are two classes that has certain collaboration with one another, and there would not be a clear purpose of a bank account without a customer.



**Transfer and TransferProcessor:** classes are also highly interdependent, as TransferProcessor needs access to transfer objects to process transactions.



**Bank Class** forms a foundation for the entire system and is responsible for connecting all parts of the program.





### 

### 7\. Object-Oriented Programming



To make our bank possible, we have been using Object-Oriented Programming through



**Encapsulation:** Encapsulation is a concept used to restrict and protect data. Data can be protected by assigning it access modifiers such as public, private, protected, or internal. These determine the level of protection for the data and how other parts of the code may access it.



**Example from our code:** We have chosen to protect access to the user’s PIN by making it private, while the username is exposed via a public get, allowing other classes to read it, along with a private set, which ensure that only the class itself can modify it.





**Inheritance:** The concept describes how a class can inherit properties, fields, and methods from a base class, which gives the classes many shared characteristics. However, the subclass does not inherit the constructor from the base class, instead, the constructor can be accessed by being called from the subclass, thereby allowing the base class to handle a portion of the data using its own constructor.



**Example from our code:** In our work, we have it set up so that Admin and Customer inherit from User class and SavingsAccount inherits from BankAccount.





**Polymorphism:** Through polymorphism, subclasses of base classes gain the ability to override methods from the base class, allowing the method to be modified.



**Example from our code:** Since all of our classes inherits from the Object class, we have overridden the ToString() method inherited from Object, this makes it possible to output custom text about an object when it is referenced within a Console.WriteLine statement.





**Abstraction:** By making a class abstract, you can establish foundational information and functionality, and the allow other classes to inherit from it. The subclass can inherit this information and functionality, subsequently becoming a more specific class based on that same foundation.



**Example from our code:** In our project, the User class is an abstract class that defines the information a user class should contain, such as a PIN code and a username. Admin and Customer can then inherit this information and be configured as their respective account types.





### 

### 8\. Application Workflow



The program starts by prompting the user to enter a username and PIN, if the login is successful, either a customer menu or an admin menu is displayed, depending on the account type. The customer menu presents various banking options, while the admin menu offers a range of administrative options to choose from.



### 

### 9\. Team Contributions



**Joel:** User, Customer, Admin and BankAccountRegistry.

**Zandra**: BankAccount, SavingsAccount and Loan.

**Pierre:** TransferProcessor and TransactionHistory.

**Liam:** Menu and Bank.



### 

### 10\. Installation and Execution



Clone the project’s GitHub URL using a compatible IDE, build the project, and launch it via Program.cs.





### 

### 11\. Future Improvements



The next course in our program covers databases. Implementing databases would likely have worked very well for our project, as we have many types of information that could be stored in that way.



Then, we could certainly make the login process more secure, by hashing the login credentials in some way, using knowledge that we will learn later on.



Finally, It is always possible to clean up the code a bit, come up with simpler solutions that still accomplish the task, as well as to improve the user experience with more pleasant and clearer text and menus.

