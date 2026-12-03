using System.Runtime.CompilerServices;
using System.Threading.Channels;

List<Dictionary<string, dynamic>> goodsList = new List<Dictionary<string,
dynamic>>
{
 new Dictionary<string, dynamic>
 {
 {"name", "机械键盘"},
 {"price", 299.99},
 {"code", "G001"},
 {"stock", 120}
 },
 new Dictionary<string, dynamic>
 {
 {"name", "无线鼠标"},
 {"price", 89.50},
 {"code", "G002"},
 {"stock", 356}
 },
 new Dictionary<string, dynamic>
 {
 {"name", "27寸显示器"},
 {"price", 1299.00},
 {"code", "G003"},
 {"stock", 48}
 },
 new Dictionary<string, dynamic>
 {
 {"name", "电竞耳机"},
 {"price", 199.00},
 {"code", "G004"},
 {"stock", 85}
 },
 new Dictionary<string, dynamic>
 {
 {"name", "电脑支架"},
 {"price", 69.90},
 {"code", "G005"},
 {"stock", 210}
 }
};

Console.WriteLine("请输入按什么排序，price还是stock？");
string x = Console.ReadLine();
if(x == "price" || x== "stock" &&x!=null)
{
    List<dynamic> pp = new();

    for (int j = 0; j < goodsList.Count - 1; j++)
    {
        for (int i = 0; i < goodsList.Count - 1 - j; i++)
        {
            if (goodsList[i][x] > goodsList[i + 1][x])
            {
                var tmp = goodsList[i];
                goodsList[i] = goodsList[i + 1];
                goodsList[i + 1] = tmp;
            }
        }
    }
    Console.WriteLine("请输入ASC升序还是DSC降序");
    string xx = Console.ReadLine();
    if (xx == "DSC" || xx == "ASC")
    {
        if(xx=="DSC")
        {
            goodsList.Reverse();
        }

        Console.WriteLine("排序结果为");

        foreach (var item in goodsList)
        {
            Console.WriteLine($"商品名称：{item["name"]}，价格：{item["price"]}，库存：{item["stock"]}，商品编码：{item["code"]}");
        }

    }
    else
        Console.WriteLine("输入错误，请重新输入");































}
else
{
    Console.WriteLine("输入错误，请重新输入");
}
