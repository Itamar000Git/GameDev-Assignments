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

class Result
{

    /*
     * Complete the 'encryption' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string encryption(String s)
    {
        String no_spaces= s.Replace(" ", "");
        int L = no_spaces.Length; 
        double root = Math.Sqrt(L);
        int rows= (int)Math.Floor(root);
        int cols = (int)Math.Ceiling(root);
        StringBuilder res= new StringBuilder();
        if(cols * rows < L){
            rows++;
        } 

        for(int c = 0; c < cols; c++){
            for(int r = 0; r < rows; r++){
                int idx = r * cols+c;
                if (idx < L){
                    res.Append(no_spaces[idx]);
                }
            }
            if (c < cols - 1)
                res.Append(' ');
        }
        return res.ToString();

    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.encryption(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
