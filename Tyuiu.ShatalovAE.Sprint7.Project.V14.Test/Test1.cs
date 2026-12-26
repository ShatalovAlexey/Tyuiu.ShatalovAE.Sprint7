using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint7.Project.V14.Lib;

[TestClass]
public class RouteCsvTests
{
    [TestMethod]
    public void SaveAndLoad_PreservesRoute()
    {
        string path = Path.GetTempFileName();
        try
        {
            var route = new Route
            {
                Number = "22A",
                TransportType = "Автобус, \"Экспресс\"",
                TravelMinutes = 28
            };
            RouteCsv.Save(path, new List<Route> { route });
            var loaded = RouteCsv.Load(path);

            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual("22A", loaded[0].Number);
            Assert.AreEqual("Автобус, \"Экспресс\"", loaded[0].TransportType);
            Assert.AreEqual(28, loaded[0].TravelMinutes);
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void SaveAndLoad_EmptyListStaysEmpty()
    {
        string path = Path.GetTempFileName();
        try
        {
            RouteCsv.Save(path, new List<Route>());
            Assert.AreEqual(0, RouteCsv.Load(path).Count);
        }
        finally { File.Delete(path); }
    }
}