using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace ErpToXml
{
    #region 亂數處理
    public class RealRandom 
    { 
     /// <summary>
     /// 產生0-1之間的實數亂數，由Random.NextDouble()實做
     /// </summary>
     /// <returns>0-1之間的亂數</returns>

     public static double NextDouble() 
     {
         Random rnd = new Random(Guid.NewGuid().GetHashCode());
         return rnd.NextDouble();
     }
  

    /// <summary>
    /// 產生指定範圍內的亂數，由Random.NextDouble()實做
     /// </summary>
    /// <param name="minValue">開始值</param>
     /// <param name="maxValue">結束值</param>
     /// <returns>亂數</returns>

     public static double NextDouble(double minValue, double maxValue)
     {
         Random rnd = new Random(Guid.NewGuid().GetHashCode());
         return minValue + rnd.NextDouble() * (maxValue - minValue);
     }

  

     /// <summary>
    /// 產生指定範圍內的整數亂數，由Random.Next()實做
    /// </summary>
     /// <param name="minValue">開始值</param>
    /// <param name="maxValue">結束值</param>
    /// <returns>整數亂數</returns>
     public static List<int> Next(int minValue, int maxValue, int counts) 
    {
        List<int> revalue = new List<int>();
         for(int i=0;i<counts;i++)
         {
             bool isok = true;
             Random rnd = new Random(Guid.NewGuid().GetHashCode());
             int temp = rnd.Next(minValue, maxValue);
             foreach(int sovalue in revalue)
             {
                 if(sovalue==temp)
                 {
                     isok = false;
                     break;
                 }
             }
             if (isok) revalue.Add(temp);
         }

         return revalue;
    }
     public static int Next(int minValue, int maxValue)
     {
        Random rnd = new Random(Guid.NewGuid().GetHashCode());
        int temp = rnd.Next(minValue, maxValue);
        return temp;
     }
 

    /// <summary>
     /// 產生正負一的亂數
  /// </summary>
     /// <returns>隨機的0或1</returns>
     public static int NextPNOne() 
    {
        Random rnd = new Random(Guid.NewGuid().GetHashCode());
      return rnd.NextDouble() < 0.5 ? -1 : 1;
     }

}
    #endregion
    class winformlib
    {
        public static int AtoB(DataGridView Aordg, DataGridView Bdsdg)
        {
            DataTable ordt = (DataTable)Aordg.DataSource;
            DataTable dsdt = (DataTable)Bdsdg.DataSource;
            List<int> li = new List<int>();
            for (int j = Aordg.SelectedRows.Count - 1; j >= 0; j--)
            {
                bool norows = true;
                foreach (DataGridViewRow dgr4 in Bdsdg.Rows)
                {
                    if (Aordg.SelectedRows[j].Cells[0].Value.ToString().Trim() == dgr4.Cells[0].Value.ToString().Trim())
                    {
                        norows = false;
                        break;
                    }
                }
                if (norows)
                {
                    int tmp2 = Aordg.SelectedRows[j].Index;
                    li.Add(Aordg.SelectedRows[j].Index);
                    dsdt.ImportRow(ordt.Rows[tmp2]);
                }
            }

            if (li.Count > 0)
            {
                for (int i = li.Count - 1; i >= 0; i--)
                {
                    int tmp = li[i];
                    Aordg.Rows.RemoveAt(tmp);
                }
            }
            Bdsdg.DataSource = DatatableSort(dsdt, "InvoiceNumber asc");
            return Bdsdg.Rows.Count;
        }
        public static int allAtoB(DataGridView Aordg, DataGridView Bdsdg)
        {
            DataTable ordt = (DataTable)Aordg.DataSource;
            DataTable dsdt = (DataTable)Bdsdg.DataSource;
            for (int j = 0; j < ordt.Rows.Count; j++)
            {
                dsdt.ImportRow(ordt.Rows[j]);
            }
            ordt.Rows.Clear();
            Bdsdg.DataSource = DatatableSort(dsdt, "InvoiceNumber asc");
            return dsdt.Rows.Count;

        }
        public static DataTable DatatableSort(DataTable ordt, string sortField)
        {
            DataView dv = new DataView(ordt);
            dv.Sort = sortField;
            return dv.ToTable();
        }
        public static int AtoB(DataGridView Aordg, DataGridView Bdsdg, string sortField)
        {
            DataTable ordt = (DataTable)Aordg.DataSource;
            DataTable dsdt = (DataTable)Bdsdg.DataSource;
            List<int> li = new List<int>();
            for (int j = Aordg.SelectedRows.Count - 1; j >= 0; j--)
            {
                bool norows = true;
                foreach (DataGridViewRow dgr4 in Bdsdg.Rows)
                {
                    if (Aordg.SelectedRows[j].Cells[0].Value.ToString().Trim() == dgr4.Cells[0].Value.ToString().Trim())
                    {
                        norows = false;
                        break;
                    }
                }
                if (norows)
                {
                    int tmp2 = Aordg.SelectedRows[j].Index;
                    li.Add(Aordg.SelectedRows[j].Index);
                    dsdt.ImportRow(ordt.Rows[tmp2]);
                }
            }

            if (li.Count > 0)
            {
                for (int i = li.Count - 1; i >= 0; i--)
                {
                    int tmp = li[i];
                    Aordg.Rows.RemoveAt(tmp);
                }
            }
            Bdsdg.DataSource = DatatableSort(dsdt,sortField);
            return Bdsdg.Rows.Count;
        }
        public static int allAtoB(DataGridView Aordg, DataGridView Bdsdg, string sortField)
        {
            DataTable ordt = (DataTable)Aordg.DataSource;
            DataTable dsdt = (DataTable)Bdsdg.DataSource;
            for (int j = 0; j < ordt.Rows.Count; j++)
            {
                dsdt.ImportRow(ordt.Rows[j]);
            }
            ordt.Rows.Clear();
            Bdsdg.DataSource = DatatableSort(dsdt, sortField);
            return dsdt.Rows.Count;

        }

    }
}
