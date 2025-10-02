using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RKPC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PokemonCardModel _bellsprout;
        private PokemonCardModel _charmander;
        private PokemonCardModel _squirtle;
        public MainWindow()
        {
            InitializeComponent();


            _bellsprout = new PokemonCardModel
            {
                Name = "Bellsprout",
                Hp = "60",
                SubInfo= "NO. 0069  Flower Pokemon  HT: 2'4''  WT: 8.8 lbs.",
                ElementType=ElementType.Grass,
                attacks =
                {
                    new PokemonAttack
                    {
                        Name="Cut",
                        Damage="10",
                        Description=""
                    },
                    new PokemonAttack
                    {
                        Name="Bind Down",
                        Damage = "20",
                        Description="During your opponent's next turn, the Defending Pokemon can't restreat."
                    }
                },
                Weakness= "",
                Ressistance="Water",
                Retreat="Go home",
                SetNumber="069/165",
                FooterText= "Its bud looks like a human face. Because of the bud, it is rumored to be a type of legandary mandadrake plant.",
                Rarity="DOT"
            };

            _charmander = new PokemonCardModel
            {
                Name = "Charmander",
                Hp = "70",
                SubInfo = "NO----",
                ElementType = ElementType.Fire,
                attacks =
                {
                    new PokemonAttack
                    {
                        Name="Attack 1",
                        Damage="60",
                        Description="ATTACK1"
                    },
                    new PokemonAttack
                    {
                        Name="Attack 2",
                        Damage="50",
                        Description="ATTACK 2"

                    }

                }
            };
            _squirtle = new PokemonCardModel
            {
                Name = "Squirtle",
                Hp = "80",
                SubInfo = "NO----",
                ElementType = ElementType.Water,
                attacks =
                {
                    new PokemonAttack
                    {
                        Name="Attack1",
                        Damage="30",
                        Description="ATTACK1"
                    },
                    new PokemonAttack
                    {
                        Name="Attack2",
                        Damage="50",
                        Description="ATTACK2"
                    }
                }
            };

            SetUpWindow(_bellsprout);
        }

        public void OpenSelectionWindowClick(Object sender, RoutedEventArgs e)
        {
            var picker = new SelectionWindow(_bellsprout, _charmander, _squirtle) {Owner=this };
            if (picker.ShowDialog() == true)
            {
                SetUpWindow(picker.SelectedPokemon);
            }
        }
        public void SetUpWindow(PokemonCardModel pokemon)
        {
            NameTextBlock.Text = pokemon.Name;
            HpTextBlock.Text = pokemon.Hp;
            SubInfoTextBlock.Text = pokemon.SubInfo;
            
            
            AttackName1TextBlock.Text = pokemon.attacks[0].Name;
            DMG1TextBlock.Text = pokemon.attacks[0].Damage;
            Description1TextBlock.Text = pokemon.attacks[0].Description;

            AttackName2TextBlock.Text = pokemon.attacks[1].Name;
            DMG2TextBlock.Text = pokemon.attacks[1].Damage;
            Description2TextBlock.Text = pokemon.attacks[1].Description;

            //WeaknessTextBlock.Text = pokemon.Weakness;
            //ResistanceTextBlock.Text = pokemon.Ressistance;
            //RetreatTextBlock.Text = pokemon.Retreat;

            //SetNumberTextBlock.Text = pokemon.SetNumber;
            //FooterTextTextBlock.Text = pokemon.FooterText;
        }
    }
}