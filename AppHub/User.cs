using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppHub
{
  public   class User
    {
      public string Name;
      public string Password;
      public static int count = -1;
      public int Scount = -1;
      public  students[] std = new students[20];


      public void setUser(string n, string p)
      {
          Name = n;
          Password = p;
      }
    }
  public class students
  {
     // public  int scount = -1;
      public string name;
      public string section;
      public string level;
      public string subject;
      public string degree;
      public string photo;

      public void setstudent(string n, string s, string l, string su, string de,string p)
      {
          name = n;
          section = s;
          level = l;
          subject = su;
          degree = de;
          photo = p;
      }


  }
}
