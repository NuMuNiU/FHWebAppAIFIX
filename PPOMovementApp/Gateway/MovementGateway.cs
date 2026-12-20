using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMApp.Models;
using HRMApp.Models.ViewModels;

namespace HRMApp.Gateway
{
    public class MovementGateway:Gateway
    {
        public int Save(Movement movement)
        {
            try
            {
                Query = "INSERT INTO Movement VALUES(@enrollNo,@rcvFrom,@rcvNote,@rcvSts,@rcvReason,@rcvDate,@sentTo,@sentNote,@sentSts,@sentReason,@sentDate,@sentBy,@enrollSts,@rcvYN,@newYN)";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@enrollNo", movement.EnrollNo);
                Command.Parameters.AddWithValue("@rcvFrom", movement.RcvFrom);
                Command.Parameters.AddWithValue("@rcvNote", movement.RcvNote);
                Command.Parameters.AddWithValue("@rcvSts", movement.RcvSts);
                Command.Parameters.AddWithValue("@rcvReason", movement.RcvReason);
                Command.Parameters.AddWithValue("@rcvDate", movement.RcvDate);
                Command.Parameters.AddWithValue("@sentTo", movement.SentTo);
                Command.Parameters.AddWithValue("@sentNote", movement.SentNote);
                Command.Parameters.AddWithValue("@sentSts", movement.SentSts);
                Command.Parameters.AddWithValue("@sentReason", movement.SentReason);
                Command.Parameters.AddWithValue("@sentDate", movement.SentDate);
                Command.Parameters.AddWithValue("@sentBy", movement.SentBy);
                Command.Parameters.AddWithValue("@enrollSts", movement.EnrollSts);
                Command.Parameters.AddWithValue("@rcvYN", movement.RcvYN);
                Command.Parameters.AddWithValue("@newYN", movement.NewYN);

                ConnectionOpen();

                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Save Movement");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int SendSelectd(Movement movement, string selected)
        {
            try
            {
                Query = "INSERT INTO Movement";
                Query = Query + " Select EnrollNo,SentBy,SentNote,SentSts,SentReason,SentDate,@sentTo,@sentNote,@sentSts,@sentReason,@sentDate,@sentBy,@enrollSts,@rcvYN,@newYN FROM Movement";
                Query = Query + " WHERE MoveId IN ("+ selected +")";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@sentTo", movement.SentTo);
                Command.Parameters.AddWithValue("@sentNote", movement.SentNote);
                Command.Parameters.AddWithValue("@sentSts", movement.SentSts);
                Command.Parameters.AddWithValue("@sentReason", movement.SentReason);
                Command.Parameters.AddWithValue("@sentDate", movement.SentDate);
                Command.Parameters.AddWithValue("@sentBy", movement.SentBy);
                Command.Parameters.AddWithValue("@enrollSts", movement.EnrollSts);
                Command.Parameters.AddWithValue("@rcvYN", movement.RcvYN);
                Command.Parameters.AddWithValue("@newYN", movement.NewYN);

                //Command.Parameters.AddWithValue("@selected", selected);

                ConnectionOpen();

                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Save Movement");
            }
            finally
            {
                ConnectionClose();
            }
        }


        public int Edit(Movement movement)
        {
            try
            {
                Query = "UPDATE Movement SET EnrollNo=@enrollNo, RcvFrom=@rcvFrom, RcvNote=@rcvNote, RcvSts=@rcvSts, RcvReason=@rcvReason, RcvDate=@rcvDate, SentTo=@sentTo, SentNote=@sentNote, SentSts=@sentSts, SentReason=@sentReason, SentDate=@sentDate, SentBy=@sentBy, EnrollSts=@enrollSts, RcvYN=@rcvYN WHERE MoveId=@moveId";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@moveId", movement.MoveId);
                Command.Parameters.AddWithValue("@enrollNo", movement.EnrollNo);
                Command.Parameters.AddWithValue("@rcvFrom", movement.RcvFrom);
                Command.Parameters.AddWithValue("@rcvNote", movement.RcvNote);
                Command.Parameters.AddWithValue("@rcvSts", movement.RcvSts);
                Command.Parameters.AddWithValue("@rcvReason", movement.RcvReason);
                Command.Parameters.AddWithValue("@rcvDate", movement.RcvDate);
                Command.Parameters.AddWithValue("@sentTo", movement.SentTo);
                Command.Parameters.AddWithValue("@sentNote", movement.SentNote);
                Command.Parameters.AddWithValue("@sentSts", movement.SentSts);
                Command.Parameters.AddWithValue("@sentReason", movement.SentReason);
                Command.Parameters.AddWithValue("@sentDate", movement.SentDate);
                Command.Parameters.AddWithValue("@sentBy", movement.SentBy);
                Command.Parameters.AddWithValue("@enrollSts", movement.EnrollSts);
                Command.Parameters.AddWithValue("@rcvYN", movement.RcvYN);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Edit Movement");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int Delete(int moveId)
        {
            try
            {
                Query = "DELETE Movement WHERE MoveId=@moveId";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@moveId", moveId);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Delete Movement");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<Movement> GetAllMovement()
        {
            try
            {
                Query = "SELECT * FROM Movement";

                Command = new SqlCommand(Query, Connection);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<Movement> movementList = new List<Movement>();

                while (Reader.Read())
                {
                    Movement movement = new Movement();

                    movement.MoveId = (int)Reader["MoveId"];
                    movement.EnrollNo = Reader["EnrollNo"].ToString();
                    movement.RcvFrom = (int)Reader["RcvFrom"];
                    movement.RcvNote = Reader["RcvNote"].ToString();
                    movement.RcvSts = Reader["RcvSts"].ToString();
                    movement.RcvReason = Reader["RcvReason"].ToString();
                    movement.RcvDate = (DateTime)Reader["RcvDate"];
                    movement.SentTo = (int)Reader["SentTo"];
                    movement.SentNote = Reader["SentNote"].ToString();
                    movement.SentSts = Reader["SentSts"].ToString();
                    movement.SentReason = Reader["SentReason"].ToString();
                    movement.SentDate = (DateTime)Reader["SentDate"];
                    movement.SentBy = (int)Reader["SentBy"];
                    movement.EnrollSts = Reader["EnrollSts"].ToString();
                    movement.RcvYN = Reader["RcvYN"].ToString();

                    movementList.Add(movement);
                }
                ReaderClose();
                ConnectionClose();
                return movementList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Movement List");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public Movement GetMovementById(int moveId)
        {
            try
            {
                Query = "SELECT * FROM Movement WHERE MoveId=@moveId";

                Command = new SqlCommand(Query, Connection);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                Movement movement = new Movement();

                while (Reader.Read())
                {
                    movement.MoveId = (int)Reader["MoveId"];
                    movement.EnrollNo = Reader["EnrollNo"].ToString();
                    movement.RcvFrom = (int)Reader["RcvFrom"];
                    movement.RcvNote = Reader["RcvNote"].ToString();
                    movement.RcvSts = Reader["RcvSts"].ToString();
                    movement.RcvReason = Reader["RcvReason"].ToString();
                    movement.RcvDate = (DateTime)Reader["RcvDate"];
                    movement.SentTo = (int)Reader["SentTo"];
                    movement.SentNote = Reader["SentNote"].ToString();
                    movement.SentSts = Reader["SentSts"].ToString();
                    movement.SentReason = Reader["SentReason"].ToString();
                    movement.SentDate = (DateTime)Reader["SentDate"];
                    movement.SentBy = (int)Reader["SentBy"];
                    movement.EnrollSts = Reader["EnrollSts"].ToString();
                    movement.RcvYN = Reader["RcvYN"].ToString();
                }

                ReaderClose();
                ConnectionClose();
                return movement;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Movement");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<ViewMovement> GetAllViewMovement()
        {
            try
            {
                Query = "SELECT * FROM ViewMovement ORDER BY EnrollNo,RcvDate";

                Command = new SqlCommand(Query, Connection);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<ViewMovement> viewMovementList = new List<ViewMovement>();

                while (Reader.Read())
                {
                    ViewMovement viewMovement = new ViewMovement();

                    viewMovement.MoveId = (int)Reader["MoveId"];
                    viewMovement.EnrollNo = Reader["EnrollNo"].ToString();
                    viewMovement.RcvFrom = (int)Reader["RcvFrom"];
                    viewMovement.RcvNote = Reader["RcvNote"].ToString();
                    viewMovement.RcvSts = Reader["RcvSts"].ToString();
                    viewMovement.RcvReason = Reader["RcvReason"].ToString();
                    viewMovement.RcvDate = (DateTime)Reader["RcvDate"];
                    viewMovement.SentTo = (int)Reader["SentTo"];
                    viewMovement.SentNote = Reader["SentNote"].ToString();
                    viewMovement.SentSts = Reader["SentSts"].ToString();
                    viewMovement.SentReason = Reader["SentReason"].ToString();
                    viewMovement.SentDate = (DateTime)Reader["SentDate"];
                    viewMovement.EnrollSts = Reader["EnrollSts"].ToString();
                    viewMovement.SentBy = (int)Reader["SentBy"];
                    viewMovement.SentByName = Reader["SentByName"].ToString();
                    viewMovement.RcvFromName = Reader["RcvFromName"].ToString();
                    viewMovement.SentToName = Reader["SentToName"].ToString();
                    viewMovement.RcvYN = Reader["RcvYN"].ToString();
                    viewMovementList.Add(viewMovement);
                }
                ReaderClose();
                ConnectionClose();
                return viewMovementList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get ViewMovement List");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<ViewMovement> GetAllViewMovementNotReceivedBySentTo(int sentTo)
        {
            try
            {
                Query = "SELECT * FROM ViewMovement WHERE SentTo=@sentTo AND RcvYN<>'Y'";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@sentTo", sentTo);

                    ConnectionOpen();

                Reader = Command.ExecuteReader();

                List<ViewMovement> viewMovementList = new List<ViewMovement>();

                while (Reader.Read())
                {
                    ViewMovement viewMovement = new ViewMovement();

                    viewMovement.MoveId = (int)Reader["MoveId"];
                    viewMovement.EnrollNo = Reader["EnrollNo"].ToString();
                    viewMovement.RcvFrom = (int)Reader["RcvFrom"];
                    viewMovement.RcvNote = Reader["RcvNote"].ToString();
                    viewMovement.RcvSts = Reader["RcvSts"].ToString();
                    viewMovement.RcvReason = Reader["RcvReason"].ToString();
                    viewMovement.RcvDate = (DateTime)Reader["RcvDate"];
                    viewMovement.SentTo = (int)Reader["SentTo"];
                    viewMovement.SentNote = Reader["SentNote"].ToString();
                    viewMovement.SentSts = Reader["SentSts"].ToString();
                    viewMovement.SentReason = Reader["SentReason"].ToString();
                    viewMovement.SentDate = (DateTime)Reader["SentDate"];
                    viewMovement.EnrollSts = Reader["EnrollSts"].ToString();
                    viewMovement.SentBy = (int)Reader["SentBy"];
                    viewMovement.SentByName = Reader["SentByName"].ToString();
                    viewMovement.RcvFromName = Reader["RcvFromName"].ToString();
                    viewMovement.SentToName = Reader["SentToName"].ToString();
                    viewMovement.RcvYN = Reader["RcvYN"].ToString();

                    viewMovementList.Add(viewMovement);
                }
                ReaderClose();
                ConnectionClose();
                return viewMovementList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get ViewMovement List");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public ViewMovement GetViewMovementNotRcvByEnrollNo(int sentTo, string enrollNo)
        {
            try
            {
                Query = "SELECT * FROM ViewMovement WHERE EnrollNo=@enrollNo AND SentTo=@sentTo AND RcvYN<>'Y'";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@enrollNo", enrollNo);
                Command.Parameters.AddWithValue("@sentTo", sentTo);

                if (Connection.State == ConnectionState.Closed)
                {
                    ConnectionOpen();
                }

                Reader = Command.ExecuteReader();

                ViewMovement viewMovement = new ViewMovement();

                while (Reader.Read())
                {
                    viewMovement.MoveId = (int)Reader["MoveId"];
                    viewMovement.EnrollNo = Reader["EnrollNo"].ToString();
                    viewMovement.RcvFrom = (int)Reader["RcvFrom"];
                    viewMovement.RcvNote = Reader["RcvNote"].ToString();
                    viewMovement.RcvSts = Reader["RcvSts"].ToString();
                    viewMovement.RcvReason = Reader["RcvReason"].ToString();
                    viewMovement.RcvDate = (DateTime)Reader["RcvDate"];
                    viewMovement.SentTo = (int)Reader["SentTo"];
                    viewMovement.SentNote = Reader["SentNote"].ToString();
                    viewMovement.SentSts = Reader["SentSts"].ToString();
                    viewMovement.SentReason = Reader["SentReason"].ToString();
                    viewMovement.SentDate = (DateTime)Reader["SentDate"];
                    viewMovement.EnrollSts = Reader["EnrollSts"].ToString();
                    viewMovement.SentBy = (int)Reader["SentBy"];
                    viewMovement.SentByName = Reader["SentByName"].ToString();
                    viewMovement.RcvFromName = Reader["RcvFromName"].ToString();
                    viewMovement.SentToName = Reader["SentToName"].ToString();
                    viewMovement.RcvYN = Reader["RcvYN"].ToString();

                }
                ReaderClose();
                ConnectionClose();
                return viewMovement;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get ViewMovement");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int GetNewMovementCountBySentTo(int sentTo)
        {
            try
            {
                Query = "SELECT ISNULL(COUNT(MoveId),0) AS Total FROM Movement WHERE SentTo=@sentTo AND RcvYN<>'Y'";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@sentTo", sentTo);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                int total = 0;

                while (Reader.Read())
                {
                    total = (int)Reader["Total"];
                }

                ReaderClose();
                ConnectionClose();
                return total;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get ViewMovement List");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int ReceivedYes(int moveId)
        {
            Query = "Update Movement SET RcvYN='Y' WHERE MoveId=@moveId";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@moveId", moveId);

            ConnectionOpen();
            int rowAffected = Command.ExecuteNonQuery();
            ConnectionClose();
            return rowAffected;
        }

        public int ReceivedYesSelected(string selected)
        {
            Query = "Update Movement SET RcvYN='Y' WHERE MoveId IN ("+ selected +")";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@selected", selected);

            ConnectionOpen();
            int rowAffected = Command.ExecuteNonQuery();
            ConnectionClose();
            return rowAffected;
        }

        public int UpdateEnrollStatus(string enrollNo, string enrollSts)
        {
            Query = "Update Movement SET EnrollSts=@enrollSts WHERE EnrollNo=@enrollNo";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@enrollNo", enrollNo);
            Command.Parameters.AddWithValue("@enrollSts", enrollSts);

            ConnectionOpen();
            int rowAffected = Command.ExecuteNonQuery();
            ConnectionClose();
            return rowAffected;
        }

        public int UpdateEnrollStatusSelected(string selected, string enrollSts)
        {
            Query = "Update Movement SET EnrollSts=@enrollSts WHERE EnrollNo IN (SELECT DISTINCT EnrollNo FROM Movement WHERE MoveId IN ("+ selected +"))";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@enrollSts", enrollSts);

            ConnectionOpen();
            int rowAffected = Command.ExecuteNonQuery();
            ConnectionClose();
            return rowAffected;
        }

        public bool IsSavedNew(string enrollNo)
        {
            Query = "SELECT EnrollNo FROM Movement WHERE EnrollNo=@enrollNo AND NewYN='Y'";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@enrollNo", enrollNo);

            ConnectionOpen();
            Reader = Command.ExecuteReader();
            bool exist = Reader.HasRows;
            ReaderClose();
            ConnectionClose();
            return exist;
        }


        public List<ViewMovement> GetAllReceivedViewMovement(int sentTo)
        {
            try
            {
                Query = "SELECT * FROM ViewMovement WHERE SentTo=@sentTo";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@sentTo", sentTo);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<ViewMovement> viewMovementList = new List<ViewMovement>();

                while (Reader.Read())
                {
                    ViewMovement viewMovement = new ViewMovement();

                    viewMovement.MoveId = (int)Reader["MoveId"];
                    viewMovement.EnrollNo = Reader["EnrollNo"].ToString();
                    viewMovement.RcvFrom = (int)Reader["RcvFrom"];
                    viewMovement.RcvNote = Reader["RcvNote"].ToString();
                    viewMovement.RcvSts = Reader["RcvSts"].ToString();
                    viewMovement.RcvReason = Reader["RcvReason"].ToString();
                    viewMovement.RcvDate = (DateTime)Reader["RcvDate"];
                    viewMovement.SentTo = (int)Reader["SentTo"];
                    viewMovement.SentNote = Reader["SentNote"].ToString();
                    viewMovement.SentSts = Reader["SentSts"].ToString();
                    viewMovement.SentReason = Reader["SentReason"].ToString();
                    viewMovement.SentDate = (DateTime)Reader["SentDate"];
                    viewMovement.EnrollSts = Reader["EnrollSts"].ToString();
                    viewMovement.SentBy = (int)Reader["SentBy"];
                    viewMovement.SentByName = Reader["SentByName"].ToString();
                    viewMovement.RcvFromName = Reader["RcvFromName"].ToString();
                    viewMovement.SentToName = Reader["SentToName"].ToString();
                    viewMovement.RcvYN = Reader["RcvYN"].ToString();

                    viewMovementList.Add(viewMovement);
                }
                ReaderClose();
                ConnectionClose();
                return viewMovementList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get ViewMovement List");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<ViewMovement> GetAllSentViewMovement(int sentBy)
        {
            try
            {
                Query = "SELECT * FROM ViewMovement WHERE SentBy=@sentBy";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@sentBy", sentBy);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<ViewMovement> viewMovementList = new List<ViewMovement>();

                while (Reader.Read())
                {
                    ViewMovement viewMovement = new ViewMovement();

                    viewMovement.MoveId = (int)Reader["MoveId"];
                    viewMovement.EnrollNo = Reader["EnrollNo"].ToString();
                    viewMovement.RcvFrom = (int)Reader["RcvFrom"];
                    viewMovement.RcvNote = Reader["RcvNote"].ToString();
                    viewMovement.RcvSts = Reader["RcvSts"].ToString();
                    viewMovement.RcvReason = Reader["RcvReason"].ToString();
                    viewMovement.RcvDate = (DateTime)Reader["RcvDate"];
                    viewMovement.SentTo = (int)Reader["SentTo"];
                    viewMovement.SentNote = Reader["SentNote"].ToString();
                    viewMovement.SentSts = Reader["SentSts"].ToString();
                    viewMovement.SentReason = Reader["SentReason"].ToString();
                    viewMovement.SentDate = (DateTime)Reader["SentDate"];
                    viewMovement.EnrollSts = Reader["EnrollSts"].ToString();
                    viewMovement.SentBy = (int)Reader["SentBy"];
                    viewMovement.SentByName = Reader["SentByName"].ToString();
                    viewMovement.RcvFromName = Reader["RcvFromName"].ToString();
                    viewMovement.SentToName = Reader["SentToName"].ToString();
                    viewMovement.RcvYN = Reader["RcvYN"].ToString();

                    viewMovementList.Add(viewMovement);
                }
                ReaderClose();
                ConnectionClose();
                return viewMovementList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get ViewMovement List");
            }
            finally
            {
                ConnectionClose();
            }
        }

    }
}
