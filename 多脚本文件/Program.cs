
using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Reflection;
using System.Text;


namespace 多脚本文件
{
  public class HtmlElement
    {
        public string name, test;
        public List<HtmlElement> elements = new List<HtmlElement>();
        private const int indentSize = 2;

        public HtmlElement() { }
        public HtmlElement(string name, string test) 
        {
            this.name = name;
            this.test = test;
        }

        private string ToStringImpl(int indent)
        {
            var sb = new StringBuilder();
            var i = new string(' ', indentSize * indent);
            sb.AppendLine($"{i}<{name}>");

            if(!string.IsNullOrWhiteSpace(test))
            {
                sb.Append(new string(' ', indentSize * (indent + 1)));
                sb.AppendLine(test);
            }

            foreach(HtmlElement e in elements)
            {
                sb.Append(e.ToStringImpl(indent + 1));
            }

            sb.AppendLine($"{i}</{name}>");

            return sb.ToString();

        }

        public override string ToString()
        {
            return ToStringImpl(0);
        }
    }

    public class HtmlBuilder
    {
        private readonly string rootname;
        HtmlElement root = new HtmlElement();

        public HtmlBuilder(string rootName)
        {
            root.name = rootName;
            rootname = rootName;

        }



        public HtmlBuilder AddChild(string childName,string childTest)
        {
            var child = new HtmlElement(childName,childTest);
            root.elements.Add(child);
            return this;
        }

        public override string ToString()
        {
            return root.ToString();
        }

        public void Clear()
        {
            root = new HtmlElement { name = rootname };
        }
    }



    internal class Program
        
    {
        
  
      

     


        static void Main(string[] args)
        {
            var builder = new HtmlBuilder("ul");
            builder.AddChild("Li", "hello").AddChild("Li", "world");
            Console.WriteLine(builder);



        }
    }
}
