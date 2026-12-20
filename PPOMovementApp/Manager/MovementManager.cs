using System;
using System.Collections.Generic;
using HRMApp.Gateway;
using HRMApp.Models;
using HRMApp.Models.ViewModels;

namespace HRMApp.Manager
{
    public class MovementManager
    {
        MovementGateway movementGateway;

        public MovementManager()
        {
            movementGateway = new MovementGateway();
        }

        public Alert Save(Movement movement)
        {
            try
            {
                if (movement.NewYN != "Y")
                {
                    movement.NewYN = "N";
                }

                if (movement.RcvNote == null)
                {
                    movement.RcvNote = "";
                }

                if (movement.SentNote == null)
                {
                    movement.SentNote = "";
                }

                if (movement.NewYN == "Y")
                {
                    if (movementGateway.IsSavedNew(movement.EnrollNo)==true)
                    {
                        return new Alert("warning", "Already Saved As New");
                    }
                }

                int rowAffected = movementGateway.Save(movement);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Saved");
                }
                return new Alert("warning", "Not Saved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Save Failed");
                throw;
            }
        }

        public Alert SendSelectd(Movement movement, string selected)
        {
            try
            {
                if (String.IsNullOrEmpty(selected))
                {
                    return new Alert("warning", "Not Selected");
                }

                movement.NewYN = "N";

                if (movement.RcvNote == null)
                {
                    movement.RcvNote = "";
                }

                if (movement.SentNote == null)
                {
                    movement.SentNote = "";
                }

                int rowAffected = movementGateway.SendSelectd(movement,selected);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Sent");
                }
                return new Alert("warning", "Not Sent");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Sent Failed");
                throw;
            }
        }

        public Alert UpdateEnrollStatus(string enrollNo, string enrollSts)
        {
            try
            {
                int rowAffected = movementGateway.UpdateEnrollStatus(enrollNo,enrollSts);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Enroll Status Updated");
                }
                return new Alert("warning", "Enroll Status Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Enroll Status Update Failed");
                throw;
            }
        }

        public Alert UpdateEnrollStatusSelected(string selected, string enrollSts)
        {
            try
            {
                int rowAffected = movementGateway.UpdateEnrollStatusSelected(selected, enrollSts);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Enroll Status Updated");
                }
                return new Alert("warning", "Enroll Status Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Enroll Status Update Failed");
                throw;
            }
        }
        public Alert Edit(Movement movement)
        {
            try
            {
                int rowAffected = movementGateway.Edit(movement);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Updated");
                }
                return new Alert("warning", "Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Update Failed");
                throw;
            }
        }

        public Alert Delete(int moveId)
        {
            try
            {
                int rowAffected = movementGateway.Delete(moveId);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Deleted");
                }
                return new Alert("warning", "Not Deleted");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Delete Failed");
                throw;
            }
        }

        public List<Movement> GetAllMovement()
        {
            return movementGateway.GetAllMovement();
        }

        public Movement GetMovementById(int moveId)
        {
            return movementGateway.GetMovementById(moveId);
        }

        public List<ViewMovement> GetAllViewMovementNotReceivedBySentTo(int sentTo)
        {
            return movementGateway.GetAllViewMovementNotReceivedBySentTo(sentTo);
        }

        public ViewMovement GetViewMovementNotRcvByEnrollNo(int sentTo, string enrollNo)
        {
            return movementGateway.GetViewMovementNotRcvByEnrollNo(sentTo,enrollNo);
        }

        public Alert ReceivedYes(int moveId)
        {
            try
            {
                int rowAffected = movementGateway.ReceivedYes(moveId);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Receive Status Updated");
                }
                return new Alert("warning", "Receive Status Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Receive Status Update Failed");
                throw;
            }

        }

        public Alert ReceivedYesSelected(string selected)
        {
            try
            {
                int rowAffected = movementGateway.ReceivedYesSelected(selected);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Receive Status Updated");
                }
                return new Alert("warning", "Receive Status Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Receive Status Update Failed");
                throw;
            }

        }

        public int GetNewMovementCountBySentTo(int sentTo)
        {
            return movementGateway.GetNewMovementCountBySentTo(sentTo);
        }

        public List<ViewMovement> GetAllViewMovement()
        {
            return movementGateway.GetAllViewMovement();
        }

        public List<ViewMovement> GetAllReceivedViewMovement(int sentTo)
        {
            return movementGateway.GetAllReceivedViewMovement(sentTo);
        }

        public List<ViewMovement> GetAllSentViewMovement(int sentBy)
        {
            return movementGateway.GetAllSentViewMovement(sentBy);
        }
    }
}