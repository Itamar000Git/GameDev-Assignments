using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;
using System.Linq;

class Result    
{

    /*
     * Complete the 'organizingContainers' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts 2D_INTEGER_ARRAY container as parameter.
     */

    public static string organizingContainers(List<List<int>> container)
    {
        int num =container.Count;
        long [] cont= new long[num];
        long [] types= new long[num];


        for (int i = 0; i < n; i++){
        long s = 0;
        for (int j = 0; j < n; j++)
        s += container[i][j];
        cont[i] = s;
        }

        for(int i=0; i<num;i++){
            long sum=0;
            for(int j=0; j<num;j++){
                sum+=container[j][i];
            }
            types[i]=sum;
        }
        Array.Sort(cont);
        Array.Sort(types);
        for(int i=0; i<num;i++){
            if(types[i]!=cont[i]){
                return "Impossible";
            }
        }
        return "Possible";



    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int q = Convert.ToInt32(Console.ReadLine().Trim());

        for (int qItr = 0; qItr < q; qItr++)
        {
            int n = Convert.ToInt32(Console.ReadLine().Trim());

            List<List<int>> container = new List<List<int>>();

            for (int i = 0; i < n; i++)
            {
                container.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(containerTemp => Convert.ToInt32(containerTemp)).ToList());
            }   

            string result = Result.organizingContainers(container);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
