using Bilguunbold_UWP.Data;
using Bilguunbold_UWP.Models;
using Bilguunbold_UWP.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Bilguunbold_UWP
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MemberDetailPage : Page
    {
        Member view = new Member();
        IRegionRepostory regionRepostory;
        IChallengeRepository challengeRepository;
        IMemberRepository memberRepository;
        bool InsertMode ;
        public MemberDetailPage()
        {
            this.InitializeComponent();
            regionRepostory = new RegionRepostory();
            challengeRepository = new ChallengeRepository();
            memberRepository = new MemberRepository();
            FillDropDown();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            view = (Member)e.Parameter;

            if (view.ID == 0) //Inserting
            {
                //Disable the delete button if adding
                btnDelete.IsEnabled = false;
                InsertMode = true;
            }
            else
            {
                InsertMode = false;
            }
        }
        private async void FillDropDown()
        {
            try
            {
                // region
                List<Region> regions = await regionRepostory.GetRegions();
                //Bind to the ComboBox
                regions = regions.OrderBy(r => r.Name).ToList();
                RegionCombo.ItemsSource = regions;
                //Now you can assign the DataContext for the page
                RegionCombo.SelectedItem =
                regions.FirstOrDefault(r => r.ID == view.RegionID);

                // challemge
                List<Challenge> challenges = await challengeRepository.GetChallenges();
                challenges = challenges.OrderBy(c => c.Name).ToList();

                ChallengeCombo.ItemsSource = challenges;
                ChallengeCombo.SelectedItem =
                    challenges.FirstOrDefault(c => c.ID == view.ChallengeID);



                this.DataContext = view;
            }
            catch (ApiException apiEx)
            {
                string errMsg = "Errors:" + Environment.NewLine;
                foreach (var error in apiEx.Errors)
                {
                    errMsg += Environment.NewLine + "-" + error;
                }
                Jeeves.ShowMessage("Problem filling Region/Challenge Selection:", errMsg);
            }
            catch (Exception ex)
            {
                if (ex.GetBaseException().Message.Contains("connection with the server"))
                {
                    Jeeves.ShowMessage("Error", "No connection with the server.");
                }
                else
                {
                    Jeeves.ShowMessage("Error", "Could not complete operation");
                }
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (view.RegionID == 0)
                {
                    Jeeves.ShowMessage("Error", "You must select Region first");
                    return;
                }
                if (view.ChallengeID == 0)
                {
                    Jeeves.ShowMessage("Error", "You must select Challenge first");
                    return;
                }

                if (InsertMode)
                {
                    await memberRepository.AddMember(view);
                }
                else
                {
                    await memberRepository.UpdateMember(view);
                }
                Frame.GoBack();
                

            }
            catch (AggregateException aex)
            {
                string errMsg = "Errors:" + Environment.NewLine;
                foreach (var exception in aex.InnerExceptions)
                {
                    errMsg += Environment.NewLine + exception.Message;
                }
                Jeeves.ShowMessage("One or more exceptions has occurred:", errMsg);
            }
            catch (ApiException apiEx)
            {
                string errMsg = "Errors:" + Environment.NewLine;
                foreach (var error in apiEx.Errors)
                {
                    errMsg += Environment.NewLine + "-" + error;
                }
                Jeeves.ShowMessage("Problem Saving the Record:", errMsg);
            }
            catch (Exception ex)
            {
                if (ex.GetBaseException().Message.Contains("connection with the server"))
                {
                    Jeeves.ShowMessage("Error", "No connection with the server.");
                }
                else
                {
                    Jeeves.ShowMessage("Error", "Could not complete operation.");
                }
            }
        }
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            string strTitle = "Confirm Delete";
            string strMsg = "Are you certain that you want to delete " + view.Summary + "?";
            ContentDialogResult result = await Jeeves.ConfirmDialog(strTitle, strMsg);
            if (result == ContentDialogResult.Secondary)
            {
                try
                {
                    await memberRepository.DeleteMember(view);
                    Frame.GoBack();
                }
                catch (AggregateException aex)
                {
                    string errMsg = "Errors:" + Environment.NewLine;
                    foreach (var exception in aex.InnerExceptions)
                    {
                        errMsg += Environment.NewLine + exception.Message;
                    }
                    Jeeves.ShowMessage("One or more exceptions has occurred:", errMsg);
                }
                catch (ApiException apiEx)
                {
                    string errMsg = "Errors:" + Environment.NewLine;
                    foreach (var error in apiEx.Errors)
                    {
                        errMsg += Environment.NewLine + "-" + error;
                    }
                    Jeeves.ShowMessage("Problem Deleting the Record:", errMsg);
                }
                catch (Exception ex)
                {
                    if (ex.GetBaseException().Message.Contains("connection with the server"))
                    {
                        Jeeves.ShowMessage("Error", "No connection with the server.");
                    }
                    else
                    {
                        Jeeves.ShowMessage("Error", "Could not complete operation");
                    }
                }
            }
        }

        private void RegionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RegionCombo.SelectedItem is Region reg)
            {
                view.RegionID = reg.ID;
            }
        }
        private void ChallengeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ChallengeCombo.SelectedItem is Challenge cha)
            {
                view.ChallengeID = cha.ID;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}

