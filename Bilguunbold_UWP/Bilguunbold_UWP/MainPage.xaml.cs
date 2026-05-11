using Bilguunbold_UWP.Data;
using Bilguunbold_UWP.Models;
using Bilguunbold_UWP.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Bilguunbold_UWP
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a <see cref="Frame">.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private readonly IRegionRepostory regionRepostory;
        private readonly IMemberRepository memberRepository;
        private readonly IChallengeRepository challengeRepository;
        public MainPage()
        {
            InitializeComponent();
            regionRepostory = new RegionRepostory();
            memberRepository = new MemberRepository();
            challengeRepository = new ChallengeRepository();
            FillDropDown();
        }
        private async void FillDropDown()
        {
            //Show Progress
            progRing.IsActive = true;
            progRing.Visibility = Visibility.Visible;

            try
            {
                List<Region> regions = await regionRepostory.GetRegions();

                foreach (var d in regions)
                {
                    System.Diagnostics.Debug.WriteLine($"ID={d.ID} Code='{d.Code}' Name='{d.Name}' Member Name='{d.Members}'");
                }

                //Add the All Option
                regions.Insert(0, new Region { ID = 0, Name = " - All Regions - " });
                //Bind to the ComboBox
                regions = regions.OrderBy(r => r.Name).ToList();
                RegionCombo.ItemsSource = regions;
                RegionCombo.SelectedIndex = 0;


                List<Challenge> challenges = await challengeRepository.GetChallenges();

                //Add the All Option
                challenges.Insert(0, new Challenge { ID = 0, Name = " - All Challenges - " });
                //Bind to the ComboBox
                challenges = challenges.OrderBy(c => c.Name).ToList();
                ChallengeCombo.ItemsSource = challenges;
                ChallengeCombo.SelectedIndex = 0;

                btnAdd.IsEnabled = true;
                ShowMembers(null, null); //2 parameters are null, so it will show all members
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
            finally
            {
                progRing.IsActive = false;
                progRing.Visibility = Visibility.Collapsed;
            }
        }
        private async void ShowMembers(int? RegionID, int? ChallengeID)
        {
            //Show Progress
            progRing.IsActive = true;
            progRing.Visibility = Visibility.Visible;

            try
            {
                List<Member> members;
                if (RegionID.GetValueOrDefault() > 0)
                {
                    members = await memberRepository.GetMembersByRegion(RegionID.GetValueOrDefault());
                }
                else if (ChallengeID.GetValueOrDefault() > 0)
                {
                    members = await memberRepository.GetMembersByChallenge(ChallengeID.Value);
                }
                else
                {
                    members = await memberRepository.GetMembers();
                }
                members = members
                    .OrderBy(m => m.LastName)
                    .ThenBy(m => m.FirstName)
                    .ToList();
                memberList.ItemsSource = members;
            }
            catch (ApiException apiEx)
            {
                string errMsg = "Errors:" + Environment.NewLine;
                foreach (var error in apiEx.Errors)
                {
                    errMsg += Environment.NewLine + "-" + error;
                }
                Jeeves.ShowMessage("Problem accessing Members:", errMsg);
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
            finally
            {
                progRing.IsActive = false;
                progRing.Visibility = Visibility.Collapsed;
            }
        }

        private void RegionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Region selRegion = (Region)RegionCombo.SelectedItem;
            Challenge selChallenge = (Challenge)ChallengeCombo.SelectedItem;
            ShowMembers(selRegion?.ID, selChallenge?.ID);
        }
        private void ChallengeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Region region = (Region)RegionCombo.SelectedItem;
            Challenge challenge = (Challenge)ChallengeCombo.SelectedItem;

            ShowMembers(region?.ID, challenge?.ID);
        }

        private void memberGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Navigate to the detail page
            Frame.Navigate(typeof(MemberDetailPage), (Member)e.ClickedItem);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Member newMem = new Member();
            newMem.DOB = DateTime.Now;

            // Navigate to the detail page
            Frame.Navigate(typeof(MemberDetailPage), newMem);
        }
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            FillDropDown();
        }

    }
    }
