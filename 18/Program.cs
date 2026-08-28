using System.Collections;
using System.Net.Mail;
using System.Runtime.InteropServices;

public class Program
{

    static void Main(string[] args)
    {
        Vertex alice = new Vertex("Alice");
        Vertex bob = new Vertex("Bob");
        Vertex candy = new Vertex("Candy");
        Vertex fred = new Vertex("Fred");
        Vertex helen = new Vertex("Helen");
        Vertex derek = new Vertex("Derek");
        Vertex gina = new Vertex("Gina");
        Vertex irena = new Vertex("Irena");
        Vertex elaine = new Vertex("Elaine");

        Vertex idris = new Vertex("Idris");
        Vertex kamil = new Vertex("Kamil");
        Vertex talia = new Vertex("Talia");
        Vertex lina = new Vertex("Lina");
        Vertex ken = new Vertex("Ken");
        Vertex marco = new Vertex("Marco");
        Vertex sasha = new Vertex("Sasha");

        alice.AddAdjacentVertices(bob);
        alice.AddAdjacentVertices(candy);
        alice.AddAdjacentVertices(derek);
        alice.AddAdjacentVertices(elaine);
        helen.AddAdjacentVertices(fred);
        helen.AddAdjacentVertices(candy);
        fred.AddAdjacentVertices(bob);
        derek.AddAdjacentVertices(gina);
        derek.AddAdjacentVertices(elaine);
        gina.AddAdjacentVertices(irena);

        idris.AddAdjacentVertices(talia);
        idris.AddAdjacentVertices(kamil);
        talia.AddAdjacentVertices(ken);
        ken.AddAdjacentVertices(marco);
        marco.AddAdjacentVertices(sasha);
        sasha.AddAdjacentVertices(lina);
        kamil.AddAdjacentVertices(lina);

        List<string> shortestPath = Vertex.ShortestPath(idris, lina);
        foreach(string s in shortestPath)
        {
            Console.WriteLine(s);
        }

        // Vertex.DfsTraverse(alice, new Dictionary<string, bool>());
        // Vertex.BfsTraverse(alice);

        // Vertex? vertexFound = Vertex.Dfs(alice, "Moeez", new Dictionary<string, bool>());
        // if(vertexFound != null)
        // {
        //     Console.WriteLine("Vertex Found");
        // }
        // else
        // {
        //     Console.WriteLine("Vertex Not Found");
        // }

        // Vertex? vertexFound = Vertex.Bfs(alice, "Irena");
        // if(vertexFound != null)
        // {
        //     Console.WriteLine("Vertex Found");
        // }
        // else
        // {
        //     Console.WriteLine("Vertex Not Found");
        // }

        City atlanta = new City("Atlanta");
        City boston = new City("Boston");
        City chicago = new City("Chicago");
        City denver = new City("Denver");
        City el_paso = new City("El Paso");
 
        atlanta.AddRoute(boston, 100);   
        atlanta.AddRoute(denver, 160);
        boston.AddRoute(chicago, 120);
        boston.AddRoute(denver, 180);
        chicago.AddRoute(el_paso, 80);
        denver.AddRoute(chicago, 40);
        denver.AddRoute(el_paso, 140);

        // List<string> shortestPath = City.DijkstraShortestPath(atlanta, el_paso);
        // foreach(string s in shortestPath)
        // {
        //     Console.WriteLine(s);
        // }
    }   

    class Vertex
    {
        string value;
        List<Vertex> adjacentVertices;

        public Vertex(string value)
        {
            this.value = value;
            adjacentVertices = new List<Vertex>();
        }

        // public void AddAdjacentVertices(Vertex vertex)
        // {
        //     adjacentVertices.Add(vertex);
        // }
        public void AddAdjacentVertices(Vertex vertex)
        {
            if (adjacentVertices.Contains(vertex))
            {
                return;
            }
            adjacentVertices.Add(vertex);
            vertex.AddAdjacentVertices(this);
        }

        public static void DfsTraverse(Vertex vertex, Dictionary<string, bool> visitedVertices){
            
            if (visitedVertices.Count() == 0)
            {
                visitedVertices = new Dictionary<string, bool>();
            }

            visitedVertices[vertex.value] = true;

            Console.WriteLine(vertex.value);

            foreach(Vertex adj in vertex.adjacentVertices)
            {
                if (visitedVertices.ContainsKey(adj.value))
                {
                    continue;
                }
                DfsTraverse(adj, visitedVertices);
            }
        }
        public static Vertex? Dfs(Vertex vertex, string serachValue, Dictionary<string, bool> visitedVertices){
            
            if (visitedVertices.Count() == 0)
            {
                visitedVertices = new Dictionary<string, bool>();
            }

            if(vertex.value == serachValue)
            {
                return vertex;
            }

            visitedVertices[vertex.value] = true;

            foreach(Vertex adj in vertex.adjacentVertices)
            {
                if (visitedVertices.ContainsKey(adj.value))
                {
                    continue;
                }
                Vertex? vertexFound = Dfs(adj, serachValue, visitedVertices);

                if (vertexFound != null)
                {
                    return vertexFound;
                }
            }
            return null;
        }

        public static void BfsTraverse(Vertex vertex)
        {
            Queue<Vertex> queue = new Queue<Vertex>();
            Dictionary<string, bool> visitedVertices = new Dictionary<string, bool>();
            visitedVertices[vertex.value] = true;
            queue.Enqueue(vertex);

            while(queue.Count() > 0)
            {
                Vertex currentVertex = queue.Dequeue();

                Console.WriteLine(currentVertex.value);
            
                foreach(Vertex adj in currentVertex.adjacentVertices)
                {
                    if (!visitedVertices.ContainsKey(adj.value))
                    {
                        visitedVertices[adj.value] = true;
                        queue.Enqueue(adj);
                    }
                }
            }
        }
        public static Vertex? Bfs(Vertex vertex, string serachValue)
        {
            Queue<Vertex> queue = new Queue<Vertex>();
            Dictionary<string, bool> visitedVertices = new Dictionary<string, bool>();
            visitedVertices[vertex.value] = true;
            if(vertex.value == serachValue)
            {
                return vertex;
            }
            queue.Enqueue(vertex);

            while(queue.Count() > 0)
            {
                Vertex currentVertex = queue.Dequeue();

                if(currentVertex.value == serachValue)
                {
                    return currentVertex;
                }
            
                foreach(Vertex adj in currentVertex.adjacentVertices)
                {
                    if (!visitedVertices.ContainsKey(adj.value))
                    {
                        visitedVertices[adj.value] = true;
                        queue.Enqueue(adj);
                    }
                }
            }
            return null;
        }

        public static List<string> ShortestPath(Vertex startVertex, Vertex finalVertex)
        {
            Queue<Vertex> queue = new Queue<Vertex>();
            Dictionary<string, bool> visitedVertices = new Dictionary<string, bool>();
            Dictionary<string, string> shortestLastVetrex = new Dictionary<string, string>();
            visitedVertices[startVertex.value] = true;
            List<string> shortestPath = new List<string>();

            queue.Enqueue(startVertex);

            while(queue.Count() > 0)
            {
                Vertex currentVertex = queue.Dequeue();
                // shortestPath.Add(currentVertex.value);

                foreach(Vertex adj in currentVertex.adjacentVertices)
                {
                    if (!visitedVertices.ContainsKey(adj.value))
                    {
                        shortestLastVetrex[adj.value] = currentVertex.value;
                        visitedVertices[adj.value] = true;
                        queue.Enqueue(adj);
                    }
                    if (adj == finalVertex)
                    {
                        queue.Clear();
                        break;
                    }
                }
            }

            string currentVertexName = finalVertex.value;

            while (currentVertexName != startVertex.value)
            {
                shortestPath.Add(currentVertexName);
                currentVertexName = shortestLastVetrex[currentVertexName];
            }
            shortestPath.Add(startVertex.value);

            shortestPath.Reverse();
            return shortestPath;
    
        }
    }

    class WeightedGraphVertex
    {
        string value;
        Dictionary<WeightedGraphVertex, int> adjacentVertices;

        public WeightedGraphVertex(string value)
        {
            this.value = value;
            adjacentVertices = new Dictionary<WeightedGraphVertex, int>();
        }

        public void AddAdjacentVertices(WeightedGraphVertex vertex, int weight)
        {
            adjacentVertices.Add(vertex, weight);
        }
    }

    class City
    {
        string name;
        Dictionary<City, int> routes;

        public City(string name)
        {
            this.name = name;
            routes = new Dictionary<City, int>();
        }

        public void AddRoute(City city, int weight)
        {
            routes.Add(city, weight);
        }

        public static List<string> DijkstraShortestPath(City startingCity, City finalDestination)
        {
            Dictionary<string, int> cheapestPricesTable = new Dictionary<string, int>();
            Dictionary<string, string> cheapestPreviousStopoverCityTable = new Dictionary<string, string>();

            Heap unvisitedCities = new Heap(new List<(City, int)>());
            Dictionary<string, bool> visitedCities = new Dictionary<string, bool>();

            cheapestPricesTable[startingCity.name] = 0;
            City? currentCity = startingCity;

            while (currentCity != null)
            {
                visitedCities[currentCity.name] = true;
                unvisitedCities.Delete(currentCity);

                foreach (KeyValuePair<City, int> adj in currentCity.routes)
                {

                    int priceThroughCurrentCity = cheapestPricesTable[currentCity.name] + adj.Value;

                    if (!visitedCities.ContainsKey(adj.Key.name))
                    {
                        unvisitedCities.Insert((adj.Key, priceThroughCurrentCity));
                    }

                    if (!cheapestPricesTable.ContainsKey(adj.Key.name) || priceThroughCurrentCity < cheapestPricesTable[adj.Key.name])
                    {
                        cheapestPricesTable[adj.Key.name] = priceThroughCurrentCity;
                        cheapestPreviousStopoverCityTable[adj.Key.name] = currentCity.name; 
                    }
                }

                currentCity = unvisitedCities.Pop();
            }

            List<string> shortestPath = new List<string>();

            string currentCityName = finalDestination.name;

            while (currentCityName != startingCity.name)
            {
                shortestPath.Add(currentCityName);
                currentCityName = cheapestPreviousStopoverCityTable[currentCityName];
            }

            shortestPath.Add(startingCity.name);

            shortestPath.Reverse();

            return shortestPath;
        }
    }

    class Heap
    {
        public List<(City, int)> data;

        public Heap(List<(City, int)> data)
        {
            this.data = data;
        }

        private (City, int) _rootNode()
        {
            return data[0];
        }
        private (City,int) _lastNode()
        {
            return data[data.Count() - 1];
        }
        private int _parentIndex(int index)
        {
            return (index - 1) / 2;
        }
        private int _leftChildIndex(int index)
        {
            return (index * 2) + 1;
        }
        private int _rightChildIndex(int index)
        {
            return (index * 2) + 2;
        }

        public void Insert((City, int) value)
        {
            data.Add(value);
            int new_node_index = data.Count() - 1;

            while (new_node_index > 0 && data[new_node_index].Item2 < data[_parentIndex(new_node_index)].Item2)
            {
                (data[new_node_index], data[_parentIndex(new_node_index)]) = (data[_parentIndex(new_node_index)], data[new_node_index]);
                new_node_index = _parentIndex(new_node_index);
            }
        }

        public City? Pop()
        {
            if (data.Count() == 0)
            {
                return null;
            }
            City nextCity = data[0].Item1;
            data[0] = data[data.Count() - 1];
            data.RemoveAt(data.Count() - 1);
            int trickle_node_index = 0;

            while (_hasLowerChild(trickle_node_index))
            {
                int lower_child_index = _lowerChildIndex(trickle_node_index);

                (data[trickle_node_index], data[lower_child_index]) = (data[lower_child_index], data[trickle_node_index]);
                trickle_node_index = lower_child_index;
            }

            return nextCity;
        }
        public void Delete(City cityToDelete)
        {

            int? deletionIndex = _searchNode(cityToDelete);

            if (deletionIndex == null)
            {
                return;
            }
            else
            {
                data[(int)deletionIndex] = data[data.Count() - 1];
                data.RemoveAt(data.Count() - 1);
                int trickle_node_index = (int)deletionIndex;

                while (_hasLowerChild(trickle_node_index))
                {
                    int larger_child_index = _lowerChildIndex(trickle_node_index);

                    (data[trickle_node_index], data[larger_child_index]) = (data[larger_child_index], data[trickle_node_index]);
                    trickle_node_index = larger_child_index;
                }
            }
        }
        private bool _hasLowerChild(int index)
        {
            return (_leftChildIndex(index) < data.Count()  && data[_leftChildIndex(index)].Item2 < data[index].Item2 ) || (_rightChildIndex(index) < data.Count()  && data[_rightChildIndex(index)].Item2 < data[index].Item2 );
        }
        private int _lowerChildIndex(int index)
        {
            if(_rightChildIndex(index) >= data.Count())
            {
                return _leftChildIndex(index);
            }

            if(data[_rightChildIndex(index)].Item2 < data[_leftChildIndex(index)].Item2)
            {
                return _rightChildIndex(index);
            }
            else
            {
                return _leftChildIndex(index);
            }
        }

        private int? _searchNode(City city)
        {
            for(int i = 0; i < data.Count(); i++)
            {
                if (data[i].Item1 == city)
                {
                    return i;
                }
            }
            return null;
        }
        
    }

}

// 1) “nail polish”, “needles”, “pins”, “hammer”
// 2) A-B-E-J-F-O-C-G-K-D-H-L-M-I-N-P,
// 3) A-B-C-D-E-F-G-H-I-J-K-L-M-N-O-P