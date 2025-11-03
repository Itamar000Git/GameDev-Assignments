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
     * Complete the 'nonDivisibleSubset' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER k
     *  2. INTEGER_ARRAY s
     */

    public static int nonDivisibleSubset(int k, List<int> s)
    {
       List<int>[] mod = new List<int>[k];
        for (int i = 0; i < k; i++){
            mod[i] = new List<int>();
        }
        for(int i=0; i<s.Count; i++){
            int pos = s[i]%k;
            mod[pos].Add(s[i]);
        }
        int L =0;
        if(mod[0].Count>0){
            L++;
        }
        if (k % 2 == 0 && mod[k/2].Count > 0){
           L++;  
        }
        for(int i=1;i<=(k-1)/2;i++){
            if(mod[i].Count>=mod[k-i].Count){
                L+=mod[i].Count;
            }else{
                L+=mod[k-i].Count;
            }
        }
        return L;

    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int n = Convert.ToInt32(firstMultipleInput[0]);

        int k = Convert.ToInt32(firstMultipleInput[1]);

        List<int> s = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(sTemp => Convert.ToInt32(sTemp)).ToList();

        int result = Result.nonDivisibleSubset(k, s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
